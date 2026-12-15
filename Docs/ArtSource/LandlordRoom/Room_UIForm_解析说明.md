# 斗地主房间 PSD 插件解析结果（D2026-12-15）

## 已做
- 把大 PSD 复制到工程：`Assets/ArtSource/LandlordRoom/Room.psd`（10.1MB，原文件仍在桌面）
- 通过插件菜单 `Assets/Psd2UIForm Editor`（选中 PSD）解析
- 生成中间资产：`Assets/ArtSource/LandlordRoom/Room_UIFormEditor.prefab`
  - 195 个节点
  - 插件默认标注：85 个 Text（mLayerType=22）、78 个 Image（mLayerType=1，markToExport=1）、31 个分组 Null

## 节点树（拼音名 → 含义）
- fangjian（房间）
  - dapaijinxingzhong（打牌进行中）
    - daojishi（倒计时）：daojishi_8miao[Text]、daojishizhong_tubiao[Image]
    - uifankuixiaoguo（UI反馈效果，7 个 Text）：jiaodizhu/bujiao/qiangdizhu/buqiang/jiabei/bujiabei/chaojijiabei
    - anniuyuwenben（按钮与文本，15 个）：chupai/buchu/tishi/mingpai/jiaodizhu/bujiao/qiangdizhu/buqiang/jiabei/bujiabei/chaojijiabei[Text]；bujiao_anniu/jiaodizhu_anniu/anniu_xiaochicun×2[Image]
    - chupaiquyu（出牌区域，示例图层，不导出）：zuoshangwanjiachupai/zijichupai/youshangwanjiachulai/ziji-dizhu-fapaideweizhi
    - dizhubiaoshi（地主标识）：dizhupaihuizhang/wanjiadangdizhuhuizhang
  - liaotian（聊天，10 个节点）
  - paizhuo / huanle_doudizhu / wanjia（玩家）
    - wanjia_ziji（自己）、zhunbei（准备：dikuang + wenzi_kaishiyouxi「开始游戏」）、wanjia_you_dizhu（右_地主）、wanjia_zuo（左）
  - beijing（背景）
  - youxijieshudanchuang（游戏结束弹窗）：shibai（失败）/ shengli（胜利）/ jixuyouxi（继续游戏）+ 遮罩
  - beilv（倍率）
  - dingbu（顶部）：fanhui/settings/jipaiqi（记牌器 26 节点）/ tuoguanqi（托管器）/ huanzhuoqi（换桌器）
  - dibugongnenglan（底部功能栏）
  - moshi_unityxuyaochuligegefangjiandebianliang（模式文本）

## 还没做的（需要插件窗口操作）
- 「导出Images」：78 张标记导出的图片还没有落到磁盘
- 「生成UIForm」：最终预制体还没生成
- 插件这些按钮在 Inspector 窗口中，headless 下我尝试反射调用其内部生成方法（jD2lxVptil）返回 False/NRE

## 观察到的缺口/问题
1. PSD 里按钮没有成组：chupai/buchu/tishi 等文本与按钮底图是平铺兄弟节点（只有 2 张 `anniu_xiaochicun`、`bujiao_anniu`、`jiaodizhu_anniu`），要生成 Button 控件需要：
   - 给每个按钮补一个「组」包住 底图 + 文本，或
   - 让插件 AI 识别用 owner(memberNodeIds) 把文本和底图合并为一个 Button
2. 出牌/不出/提示三个按钮目前**没有各自的底图**，可能还需要补图
3. 示例图层（chupaiquyu 4 张 + ziji-dizhu-fapaideweizhi）不导出

---

# 更新（D2026-12-15 19:48 PSD 补图后重新解析）

- PSD 更新为 10.5MB（补全了按钮底图），重新用插件解析，中间资产 418.6KB / 202 个节点
- 新增按钮底图（全部在 `打牌进行中/按钮与文本` 下，与文字为兄弟节点）：
  chupai_anniu、buchu_anniu、chupaitishi_anniu、bujiao_anniu、jiaodizhu_anniu、qiangdizhu_anniu、
  buqiang_anniu、jiabei_anniu、bujiabei_anniu、chaojijiabei_anniu、mingpai_anniu
- `打牌进行中/uifankuixiaoguo`（UI反馈效果）7 个 Text **不需要底图**：
  这是点击按钮后自己屏幕上即时反馈给其他玩家看的（如超级加倍），按纯 Text 处理
- 文字与底图仍是平铺兄弟节点（未分组），要变成 Button 需要：在编辑器窗口标注成 Button 组合，
  或由插件的 AI 识别用 owner(memberNodeIds) 把「底图 + 文字」合并成一个 Button

## 生成阻塞点
- 插件「导出Images」「生成UIForm」是 Inspector 窗口按钮；batchmode 下反射调用
  `Psd2UIFormConverter.jD2lxVptil` 返回 False；反射调用其打开 Prefab Stage 的
  `hOslC9H7Tr` 会在 Unity 原生层崩溃（Size overflow in allocator）
- 结论：生成这一步必须在 Unity 编辑器 GUI 里点一下