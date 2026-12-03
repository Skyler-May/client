# 斗地主大厅美术（Landlord Hall Art）

来源：`C:\Users\71081\Desktop\vendor美术ui\blandlord`
（PSD 原型、图层坐标表、预览图已备份到 `Docs/ArtSource/Landlord-Hall/`）

- 设计画布：**1280 × 720**
- 全部已导入为 **Sprite**（`textureType: 8`、`spritePixelsToUnits: 1`、`maxTextureSize: 2048`）
  PPU 设为 1，是为了让下面的坐标表可以直接当像素用。
- 命名规则：`整体` = 底框+图标+文字合成的整图（最省事，直接贴一层就行）；
  拆件（`frame/icon/text`）用于需要文字动态替换的场合。

## 文件对照表

| 中文原名 | 现文件名 | 尺寸(px) | 坐标(x,y,w,h) |
|---|---|---|---|
| 背景_已补全 | `hall_bg.png` | 1280×720 | 0, 0, 1280, 720 |
| 标题_斗地主_Logo | `hall_logo.png` | 497×155 | 391, 23, 497, 155 |
| 按钮_经典_底框 | `mode_classic_frame.png` | 258×89 | 36, 224, 258, 89 |
| 按钮_经典_图标 | `mode_classic_icon.png` | 60×60 | 67, 239, 60, 60 |
| 按钮_经典_文字 | `mode_classic_text.png` | 91×48 | 139, 248, 91, 48 |
| 按钮_经典_整体 | `mode_classic_all.png` | — | 同上组合 |
| 按钮_天地癞子_底框 | `mode_laizi_frame.png` | 258×89 | 36, 326, 258, 89 |
| 按钮_天地癞子_图标 | `mode_laizi_icon.png` | 55×56 | 67, 344, 55, 56 |
| 按钮_天地癞子_文字 | `mode_laizi_text.png` | 136×42 | 128, 351, 136, 42 |
| 按钮_天地癞子_整体 | `mode_laizi_all.png` | — | 同上组合 |
| 按钮_不洗牌_底框 | `mode_noshuffle_frame.png` | 258×89 | 36, 426, 258, 89 |
| 按钮_不洗牌_图标 | `mode_noshuffle_icon.png` | 54×56 | 68, 444, 54, 56 |
| 按钮_不洗牌_文字 | `mode_noshuffle_text.png` | 111×46 | 135, 449, 111, 46 |
| 按钮_不洗牌_整体 | `mode_noshuffle_all.png` | — | 同上组合 |
| 按钮_返回_底框 | `btn_back_frame.png` | 238×83 | 44, 584, 238, 83 |
| 按钮_返回_图标 | `btn_back_icon.png` | 52×49 | 78, 602, 52, 49 |
| 按钮_返回_文字 | `btn_back_text.png` | 78×42 | 151, 607, 78, 42 |
| 按钮_返回_整体 | `btn_back_all.png` | — | 同上组合 |
| 按钮_加入_底框 | `btn_join_frame.png` | 241×83 | 740, 583, 241, 83 |
| 按钮_加入_图标 | `btn_join_icon.png` | 52×51 | 775, 600, 52, 51 |
| 按钮_加入_文字 | `btn_join_text.png` | 83×41 | 845, 607, 83, 41 |
| 按钮_加入_整体 | `btn_join_all.png` | — | 同上组合 |
| 按钮_创建_底框 | `btn_create_frame.png` | 234×83 | 1001, 584, 234, 83 |
| 按钮_创建_图标 | `btn_create_icon.png` | 55×50 | 1040, 602, 55, 50 |
| 按钮_创建_文字 | `btn_create_text.png` | 80×43 | 1104, 607, 80, 43 |
| 按钮_创建_整体 | `btn_create_all.png` | — | 同上组合 |
| 初级场_卡片底框 | `room_lv1_frame.png` | 214×331 | 309, 216, 214, 331 |
| 初级场_图标 | `room_lv1_icon.png` | 127×75 | 352, 241, 127, 75 |
| 初级场_场次名称 | `room_lv1_name.png` | 155×59 | 338, 320, 155, 59 |
| 初级场_底分 | `room_lv1_score.png` | 80×35 | 376, 424, 80, 35 |
| 初级场_在线人数 | `room_lv1_online.png` | 131×42 | 352, 472, 131, 42 |
| 初级场_整体 | `room_lv1_all.png` | — | 同上组合 |
| 中级场_卡片底框 | `room_lv2_frame.png` | 217×331 | 535, 216, 217, 331 |
| 中级场_图标 | `room_lv2_icon.png` | 121×70 | 583, 244, 121, 70 |
| 中级场_场次名称 | `room_lv2_name.png` | 155×59 | 569, 320, 155, 59 |
| 中级场_底分 | `room_lv2_score.png` | 100×35 | 595, 424, 100, 35 |
| 中级场_在线人数 | `room_lv2_online.png` | 147×41 | 573, 473, 147, 41 |
| 中级场_整体 | `room_lv2_all.png` | — | 同上组合 |
| 高级场_卡片底框 | `room_lv3_frame.png` | 221×331 | 764, 216, 221, 331 |
| 高级场_图标 | `room_lv3_icon.png` | 120×78 | 816, 240, 120, 78 |
| 高级场_场次名称 | `room_lv3_name.png` | 158×59 | 800, 320, 158, 59 |
| 高级场_底分 | `room_lv3_score.png` | 113×36 | 823, 423, 113, 36 |
| 高级场_在线人数 | `room_lv3_online.png` | 138×42 | 808, 472, 138, 42 |
| 高级场_整体 | `room_lv3_all.png` | — | 同上组合 |
| 顶级场_卡片底框 | `room_lv4_frame.png` | 233×335 | 998, 214, 233, 335 |
| 顶级场_图标 | `room_lv4_icon.png` | 152×56 | 1039, 264, 152, 56 |
| 顶级场_场次名称 | `room_lv4_name.png` | 171×62 | 1031, 319, 171, 62 |
| 顶级场_底分 | `room_lv4_score.png` | 133×35 | 1050, 424, 133, 35 |
| 顶级场_在线人数 | `room_lv4_online.png` | 174×42 | 1032, 473, 174, 42 |
| 顶级场_外发光 | `room_lv4_glow.png` | 265×367 | 982, 198, 265, 367 |
| 顶级场_皇冠 | `room_lv4_crown.png` | 110×81 | 1058, 167, 110, 81 |
| 顶级场_整体 | `room_lv4_all.png` | — | 同上组合 |
| 预览 | `hall_preview.png` | 1280×720 | 整图预览，仅参考 |

> 坐标是「左上角原点、y 向下」的像素值（PSD 习惯）；
> 换算到 Unity 的 RectTransform（中心原点、y 向上）时：
> `左上角 = (x, -y)`，`anchoredPosition = (x + w/2 - 640, 360 - y - h/2)`（画布按 1280×720、中心对齐）。

## 目前的状态

- 美术**已就位**，但 `Prefabs/Game/Landlord/Hall.prefab` 还没有引用它们
  （当前大厅仍在用掼蛋 `Guandan/Hall/bg.png` 等共用图）
- 下一步需要改 `Assets/Editor/CardHallBuilder.cs` 里 Landlord 的配置，
  按上表坐标把 bg / logo / 3 个玩法页签 / 4 个场次卡 / 3 个底部按钮搭出来，
  再跑 `NiuMa.EditorTools.CardHallBuilder.BuildAll` + `NiuMa.Editor.BuildWebGL.BuildAll`
