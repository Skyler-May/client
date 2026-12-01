# WebGL（H5）客户端构建与部署

本文记录 vendor 棋牌客户端（Unity 2022.3 + xLua + DragonBones）的 **WebGL 打包 → 发布 → 验证** 全流程，
以及排查过的坑。目标是：换机器、换人、或几个月后回来，照着做就能跑通。

> 适用范围：`vendor/client`（Unity）+ `vendor/web-server`（Java）+ `vendor/server`（C++）+ 聚合平台 `gaming-server`。

---

## 1. 全链路结构

```
聚合平台 gaming-server:8080
   └─ POST /api/v1/casino/niuma/launch
        └─ 厂商 vendor-web:18080 /api/v1/casino/niuma/login
             └─ 返回 launchUrl = http://<host>:18095/?mode=merchant&userData=<AES>&player=..&exitToken=..
                  └─ Unity WebGL 客户端（本仓库）
                       ├─ MerchantLaunch.TryAutoLogin：解密 userData → token
                       ├─ 加载 AssetBundle（配置来自 config.json）
                       └─ 进入原厂大厅 → 9 个游戏入口
```

关键点：**平台不承载厂商页面**。`launchUrl` 指向 WebGL 静态服务（18095），不是 H5 大厅页（18090）。
H5 大厅（`web-ui/src/views/h5-ddz`）只是备用入口，不是主链路。

---

## 2. 环境要求

| 组件 | 版本/路径 | 说明 |
|---|---|---|
| Unity | `2022.3.51f1c1` | 必须装 **WebGL Build Support** 模块 |
| xLua | 随工程（`Assets/XLua`）| 桥接代码需生成，见 §3.1 |
| JDK | 21（平台）/ 8（厂商 web-server）| 平台用 JDK21，厂商 RuoYi 用 JDK8 |
| Node | 18+ | 静态服务与 H5 |
| Docker | 任意近期版本 | 厂商 6 个容器 |

---

## 3. 构建（三步，顺序不能乱）

所有命令在 `vendor/client` 目录执行；`$UNITY` 指 Unity 可执行文件。

```powershell
$UNITY = 'D:\Unity Hub\Editor\2022.3.51f1c1\Editor\Unity.exe'
$PROJ  = 'E:\my-projects\game\vendor\client'
```

> 批量构建前先确保没有别的 Unity 实例占用工程，否则会报
> `Multiple Unity instances cannot open the same project`。处理：
> `Get-Process Unity | Stop-Process -Force`，再删 `Temp/UnityLockfile`。

### 3.1 生成 xLua 桥接代码（首次或换机器必做）

```powershell
& $UNITY -quit -batchmode -projectPath $PROJ `
  -executeMethod CSObjectWrapEditor.Generator.GenAll -logFile -
```

- 产物：`Assets/XLua/Gen/`（约 122 个文件）
- **不生成会怎样**：运行时 Lua 完全不执行，控制台报

  ```
  InvalidCastException: This type must add to CSharpCallLua: NiuMa.ILuaBehaviour
  ```

  表现是：大厅空白/只有背景、弹窗关不掉、按钮没反应。**这是最容易误判成「界面做错了」的坑。**
- 该目录在 `.gitignore` 里（派生代码），换机器需重新生成（约 30 秒）。

### 3.2 打包资源与脚本

```powershell
# 一次性做完「资源包 + Lua 包 + player」
& $UNITY -quit -batchmode -projectPath $PROJ `
  -executeMethod NiuMa.Editor.BuildWebGL.BuildAll -logFile -

# 或分步
& $UNITY ... -executeMethod AssetBundleBuilder.BuildWebGLResources -logFile -   # 预制体/字体/图标
& $UNITY ... -executeMethod AssetBundleBuilder.BuildWebGLLuaScripts  -logFile -   # Lua
& $UNITY ... -executeMethod NiuMa.Editor.BuildWebGL.Build            -logFile -   # player
```

产物：

| 位置 | 内容 |
|---|---|
| `Builds/webgl/` | `index.html`、`Build/`（wasm/data/framework.js）、`TemplateData/` |
| `AssetBundle/webgl/` | `prefabs/*.ab`、`luascripts.ab`、`common.ab`、`files.txt`、`Dependencies.xml` |

配置：压缩关闭（`WebGLCompressionFormat.Disabled`）、模板 `APPLICATION:Default`。
成功标志：日志里 `[BuildWebGL] result=Succeeded ... errors=0`。

### 3.3 何时必须重打 player（重要）

`Assets/NiuMa/Resources/` 与 `Assets/Resources/` 下的资源会被**烘焙进 `webgl.data`**：

| 改了这些 | 只打 bundle 够吗 | 必须重打 player |
|---|---|---|
| `Assets/NiuMa/Resources/Prefabs/GameList.prefab`（大厅入口）| ❌ | ✅ |
| `Assets/Resources/MainManifest.xml`、`GameManifest.xml` | ❌ | ✅ |
| `Assets/NiuMa/Resources/LuaScripts/**` | ✅ 打 `BuildWebGLLuaScripts` 即可 | — |
| `Assets/NiuMa/Resources/Prefabs/Game/**`（各游戏大厅/牌桌）| ✅ 打 Resources 包即可 | — |

判断方法：改完打开页面没变化，先问「这个资源是不是在 `Resources/` 下」。

---

## 4. 发布

把产物覆盖到静态服务目录（示例：`E:\my-projects\webgl-serve`）：

```powershell
$SRC = 'E:\my-projects\game\vendor\client'
$DST = 'E:\my-projects\webgl-serve'
Copy-Item "$SRC\Builds\webgl\Build"          $DST -Recurse -Force
Copy-Item "$SRC\Builds\webgl\index.html"     $DST -Force
Copy-Item "$SRC\Builds\webgl\TemplateData"   $DST -Recurse -Force
Copy-Item "$SRC\AssetBundle\webgl\*"         "$DST\AssetBundle\webgl\" -Recurse -Force
```

目录结构（静态服务根）：

```
webgl-serve/
├─ index.html
├─ Build/            webgl.data / webgl.wasm / webgl.framework.js / webgl.loader.js
├─ TemplateData/
└─ AssetBundle/webgl/
   ├─ files.txt          # 每个包的内容哈希，客户端据此判断是否更新
   ├─ Dependencies.xml   # 包间依赖（含 common.ab 等）
   ├─ luascripts.ab
   ├─ common.ab
   └─ prefabs/*.ab
```

### 4.1 静态服务必须具备的 4 个行为

用 `E:\my-projects\serve-webgl.mjs` 起服务（`node serve-webgl.mjs <目录> 18095`），它做了：

1. **`config.json` 按请求 Host 动态生成**
   ```json
   { "httpHost": "http://<host>:18080", "assetBundleHost": "http://<host>:18095/AssetBundle/" }
   ```
   好处：同一份产物，手机用局域网 IP、桌面用 127.0.0.1 都能正确连到厂商服。
2. **文本文件兜底剥离 UTF-8 BOM**——Unity 的 `XmlDocument.LoadXml(string)` 遇到 BOM 会抛
   `XmlException: Data at the root level is invalid`，`Dependencies.xml` 曾因此加载失败。
3. **COOP/COEP 头**（`Cross-Origin-Opener/Embedder-Policy`）——线程/共享内存需要。
4. **正确 MIME**：`.wasm` 必须是 `application/wasm`，否则实例化失败。

> 不要用 `python -m http.server` 直接顶替：它既不改 config.json，也不发 COOP/COEP。

---

## 5. 验证清单

1. `http://<host>:18095/config.json` 返回的 `httpHost` 是**手机能访问到的地址**
2. 用平台下发的 launchUrl 打开页面（**不要手输地址**，需要 `mode=merchant&userData` 才能免登录）
3. 控制台应出现：
   ```
   [Merchant] userData 长度=384
   [Merchant] login ok, entering hall
   [Merchant] 退出结算 beacon 已注册
   LUA: [Hall] Popups 节点=true DlgEmail=true
   ```
4. 进入原厂大厅，看到 9 个入口（原厂 5 + 搬运 4）
5. 点进任意游戏，牌桌有手牌/按钮

> launchUrl 里的 `userData` 内含 10 分钟有效的 token，**过期后打开会退到登录页并报
> `/player/info 认证失败`**——重新调一次 launch 接口换新地址即可，不是构建问题。

---

## 6. 踩过的坑（按出现频率排序）

| 现象 | 真实原因 | 处理 |
|---|---|---|
| 大厅空白/弹窗关不掉/按钮无反应 | `Assets/XLua/Gen` 为空，Lua 未执行（`InvalidCastException: ILuaBehaviour`）| 跑 §3.1 生成桥接代码 |
| 改了预制体但界面没变 | 资源在 `Resources/`，已烘焙进 `webgl.data` | 重打 player |
| 界面只有色块、没有中文 | 用了内置字体 `LegacyRuntime/Arial`，WebGL 下无中文字形 | 用 `Assets/NiuMa/Font/W120.ttf`（已在 `common.ab`）|
| 入口点不动 | 用 `SetActive(false)` 隐藏了 `Button` 子节点，`GameEntry.Awake` 依赖 `Button/*` | 只关 `Graphic.enabled`，保留节点 |
| 客户端一直用旧包 | `files.txt` 的哈希与实际 `.ab` 不一致（发布时只拷了包没拷 `files.txt`）| 每次同时更新 `files.txt` 与 `Dependencies.xml` |
| `Dependencies.xml` 解析失败 | 文件带 UTF-8 BOM | 静态服务侧剥离 BOM |
| 打开就退到登录页 | launchUrl 过期（token 10 分钟）| 重新调 launch 接口 |
| 大厅入口全叫「经典掼蛋」 | 入口是克隆掼蛋节点，名字是**贴图**不是 Text | `Editor/CardGameEntryLabel.cs` 叠加图标/名字 |
| 卡在 `Multiple Unity instances` | 有残留 Unity 进程 | 杀进程 + 删 `Temp/UnityLockfile` |

---

## 6.1 牌桌/联调阶段的 5 个硬坑（2026-12 补充）

| 现象 | 真因 | 处理 |
|---|---|---|
| Lua 里读新加的 C# 字段是 nil、调新方法报 `attempt to call a nil value` | `Assets/XLua/Gen` 的包装代码是旧的 | **加任何 C# 成员后必须跑 `CSObjectWrapEditor.Generator.GenAll`** 再打包 |
| 出牌等带负载的消息服务端完全没反应 | 消息体里的 `venueId` 用了 Lua 自己的变量（只在 SyncResp 里赋值，而没收到 SyncResp 时为空串）| 改用 `GameManager.Instance.VenueId` |
| 出牌报「手牌中没有这些牌」 | `cardIds` 发的是 `(point<<8)\|suit` 编码 | 服务端比对的是 `PokerCard::getId()`，发 `card.id` |
| 牌桌收不到任何 `Msg*`（`has no handler`）| 预制体只挂了 `LuaBehaviour` | 牌桌必须挂 **`LuaMessageBehaviour`**（子类，负责注册 `messages` 列表）|
| 牌面图片不显示（节点/尺寸/sprite 都正常）| 头less Chrome + SwiftShader 软件渲染下大量纹理上传失败 | 真机验证；调试时可用文字兜底 |

> 另外两条：`ILuaBehaviour` **没有 Update 回调**，所有定时/轮询逻辑只能挂在消息处理里；
> 商户登录路径不会自动取 `/player/message/secret`，需要在牌桌 `Start` 主动拉取并
> `GameManager.SetMessageSecret()` 写入，否则签名是空的。
## 6.2 局域网 IP 变了怎么办

DHCP 会重新分配 IP（本项目已经从 .123 → .125 → .175 变过两次），IP 一变真机就连不上。
IP 写死在 4 个地方，用一键脚本改，不要手动改：

```powershell
# 自动选 WLAN 的 IPv4，改完打印要重启哪些服务
E:\my-projects\set-lan-ip.ps1

# 指定 IP / 只预览不改
E:\my-projects\set-lan-ip.ps1 -Ip 192.168.3.175
E:\my-projects\set-lan-ip.ps1 -WhatIfOnly
```

它改这 4 处：

| 文件 | 变量 | 作用 |
|---|---|---|
| `game/vendor/deploy/.env` | `H5_LAUNCH_BASE_URL` / `GAME_ACCESS_ADDRESS` / `GAME_WS_ADDRESS` | WebGL 启动页地址、游戏服 TCP/WS 地址 |
| `gaming-server/.../application-dev.yaml` | `public-base-url` | 厂商素材的绝对地址 |
| `gamingclub/app.json` | `apiBaseUrl` / `wsBaseUrl` / `h5GameUrl` | 真机 App 连平台 |
| `start-expo.bat` | `REACT_NATIVE_PACKAGER_HOSTNAME` | `exp://` 地址 |

**改完必须重启三样**（容器内的环境变量是启动时固化的）：

```powershell
docker compose -f E:\my-projects\game\vendor\deploy\compose.yaml up -d
E:\my-projects\start-platform.bat
E:\my-projects\start-expo.bat
```

> WebGL 静态服务（18095）的 `config.json` 是按请求 Host 动态生成的，不用改也不用重启。

验证（应回显新 IP）：

```powershell
curl.exe -s -X POST http://localhost:8080/api/v1/casino/niuma/launch `
  -H "Authorization: Bearer <token>" | Select-String launchUrl
docker exec vendor-server sh -c 'echo $ACCESS_ADDRESS $WS_ADDRESS'
# 客户端进房日志里应出现：创建成功 venue=xxx addr=<新IP>:10086
```
## 7. 新增/修改一款游戏要动哪些文件

以「跑得快」为例（已在库里，可对照）：

| 步骤 | 文件 |
|---|---|
| 1. 客户端大厅/牌桌预制体 | `Assets/Editor/CardGamePrefabBuilder.cs` 生成到 `Assets/NiuMa/Resources/Prefabs/Game/PaoDeKuai/` |
| 2. Lua 绑定 | `Assets/NiuMa/Resources/LuaScripts/Game/PaoDeKuai/{Hall,RoomList,RoomItem,Room}.lua.txt` |
| 3. 大厅入口 | `Assets/Editor/CardGameEntrySetup.cs`（克隆入口）+ `CardGameEntryLabel.cs`（名字/图标）|
| 4. 包名与依赖 | `Assets/Editor/CardGameBundleSetup.cs`（`prefabs/paodekuai.ab`）|
| 5. 清单 | `Assets/Resources/GameManifest.xml`、`MainManifest.xml` |
| 6. 大厅分发 | `Assets/NiuMa/Resources/LuaScripts/Hall/Hall.lua.txt` 增加 `OnPaoDeKuaiClick` |
| 7. 服务端 | `Server/PaoDeKuai/*`（消息定义需与 Lua 的 `_module.messages` 一致）|
| 8. 平台目录 | `gaming-server/src/main/resources/config/casino/games.json` |

改完：§3.2 重打 → §4 发布 → §5 验证。

> 打包标签（AssetBundle 名）只存在于 `.meta` 里。**重新生成预制体不会丢标签**，
> 但新建预制体忘记 `CardGameBundleSetup` 就会出现「运行时找不到包」。

---

## 8. 约定

- 容器名统一 `vendor-*`（`vendor-web`/`vendor-h5`/`vendor-server`/`vendor-mysql`/`vendor-redis`/`vendor-rabbitmq`），
  不要再叫 `niuma-*`。
- 端口：厂商 web `18080`、H5 `18090`、WebGL `18095`、游戏服 `10086/9098`、平台 `8080`、Expo `8081`。
- `Builds/` 与 `Assets/XLua/Gen/` 不入库（派生内容），见 `.gitignore`。
- 游戏图标等厂商素材放在 **vendor**（`web-server` 的 `static/icons/casino/`），平台只引用 URL，不复制素材。

---

_最后更新：随「4 款搬运游戏接入大厅 + xLua 桥接 + 免登录进桌」提交一并写入。_
