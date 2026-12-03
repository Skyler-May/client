// 斗地主大厅生成器（美术版）
//
// 设计稿：C:\Users\71081\Desktop\vendor美术ui\blandlord\斗地主大厅.psd
// 画布：1280 x 720，元素坐标来自同目录的「图层坐标.csv」
// 图片：Assets/NiuMa/Game/Landlord/Hall/（命名与坐标对照见该目录 README.md）
//
// 结构（节点名必须与 Game/Landlord/Hall.lua 里 Find 的名字一致）：
//   Hall(LuaBehaviour)
//     └ Design(1280x720 居中，所有美术都挂在它下面)
//         Bg / Logo / BtnMode0..2 / Glow / Rm1..Rm4 / Crown
//         BtnBack / BtnJoin / BtnCreate
//         RoomList(透明占位，兼容旧逻辑) / EmptyTip(隐藏) / BtnRefresh(隐藏)
//         DlgCreate / DlgJoin(隐藏)
//
// 坐标换算：PSD 是「左上角原点、y 向下」，这里用 pivot(0,1) + anchor(0,1)，
// 所以 anchoredPosition = (x, -y)，尺寸直接取 (w, h)，与 CSV 完全一致。
//
// 用法：
//   Unity.exe -quit -batchmode -projectPath <client> \
//     -executeMethod NiuMa.EditorTools.LandlordHallBuilder.Build -logFile -
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace NiuMa.EditorTools
{
    public static class LandlordHallBuilder
    {
        private const string ART = "Assets/NiuMa/Game/Landlord/Hall/";
        private const string FONT = "Assets/NiuMa/Font/W120.ttf";
        private const string PREFAB = "Assets/NiuMa/Resources/Prefabs/Game/Landlord/Hall.prefab";
        private const float DESIGN_W = 1280f;
        private const float DESIGN_H = 720f;

        [MenuItem("NiuMa/Build Landlord Hall (美术大厅)")]
        public static void Build()
        {
            Font font = AssetDatabase.LoadAssetAtPath<Font>(FONT);
            if (font == null) Debug.LogWarning("[LLHall] 缺少字体 " + FONT);

            // ---- 根节点：铺满父容器，挂 LuaBehaviour ----
            var root = new GameObject("Hall", typeof(RectTransform));
            var rootRt = root.GetComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.one;
            rootRt.offsetMin = Vector2.zero;
            rootRt.offsetMax = Vector2.zero;

            var lua = root.AddComponent<NiuMa.LuaBehaviour>();
            lua._luaScript = "Game.Landlord.Hall";

            // ---- 设计层：固定 1280x720 居中，保证坐标表可用 ----
            var design = new GameObject("Design", typeof(RectTransform));
            design.transform.SetParent(root.transform, false);
            var dRt = design.GetComponent<RectTransform>();
            dRt.anchorMin = dRt.anchorMax = new Vector2(0.5f, 0.5f);
            dRt.pivot = new Vector2(0.5f, 0.5f);
            dRt.sizeDelta = new Vector2(DESIGN_W, DESIGN_H);
            dRt.anchoredPosition = Vector2.zero;

            // ---- 背景 ----
            var bg = MakeImage("Bg", design.transform, Load("hall_bg"), Color.white);
            Stretch(bg.GetComponent<RectTransform>());

            // ---- 标题 Logo ----
            Place(MakeImage("Logo", design.transform, Load("hall_logo"), Color.white), 391, 23, 497, 155);

            // ---- 玩法页签（经典 / 天地癞子 / 不洗牌）----
            MakeArtButton("BtnMode0", design.transform, "mode_classic_all", 36, 224, 258, 89);
            MakeArtButton("BtnMode1", design.transform, "mode_laizi_all", 36, 326, 258, 89);
            MakeArtButton("BtnMode2", design.transform, "mode_noshuffle_all", 36, 426, 258, 89);

            // ---- 场次卡片：顶级场的外发光要在卡片之前（画在底下）----
            var glow = MakeImage("Glow", design.transform, Load("room_lv4_glow"), Color.white);
            Place(glow, 982, 198, 265, 367);

            // 场次卡用「拆件」拼，而不是用 room_lvN_all：
            // all 图里烘死了假的在线人数（3211人 / 456123人 …），
            // 拆开之后在线人数用 Text 显示，接上真实数据时只改 Text 即可。
            MakeTierCard("Rm1", design.transform, 1, font, 309, 216, 214, 331, 352, 241, 127, 75, 338, 320, 155, 59, 376, 424, 80, 35, 352, 472, 131, 42);
            MakeTierCard("Rm2", design.transform, 2, font, 535, 216, 217, 331, 583, 244, 121, 70, 569, 320, 155, 59, 595, 424, 100, 35, 573, 473, 147, 41);
            MakeTierCard("Rm3", design.transform, 3, font, 764, 216, 221, 331, 816, 240, 120, 78, 800, 320, 158, 59, 823, 423, 113, 36, 808, 472, 138, 42);
            MakeTierCard("Rm4", design.transform, 4, font, 998, 214, 233, 335, 1039, 264, 152, 56, 1031, 319, 171, 62, 1050, 424, 133, 35, 1032, 473, 174, 42);

            // 皇冠在顶级场卡片之后（画在上面）
            var crown = MakeImage("Crown", design.transform, Load("room_lv4_crown"), Color.white);
            Place(crown, 1058, 167, 110, 81);

            // ---- 底部三个按钮 ----
            MakeArtButton("BtnBack", design.transform, "btn_back_all", 44, 584, 238, 83);
            MakeArtButton("BtnJoin", design.transform, "btn_join_all", 740, 583, 241, 83);
            MakeArtButton("BtnCreate", design.transform, "btn_create_all", 1001, 584, 234, 83);

            // ---- 兼容旧逻辑的空节点 ----
            // RoomList 仍然保留（Hall.lua 会 Find 它），但美术大厅用固定场次卡，不再拉公共房列表
            var listGo = new GameObject("RoomList", typeof(RectTransform));
            listGo.transform.SetParent(design.transform, false);
            var listRt = listGo.GetComponent<RectTransform>();
            listRt.anchorMin = new Vector2(0f, 1f);
            listRt.anchorMax = new Vector2(0f, 1f);
            listRt.pivot = new Vector2(0f, 1f);
            listRt.sizeDelta = new Vector2(922f, 333f);
            listRt.anchoredPosition = new Vector2(309f, -216f);

            var empty = MakeText("EmptyTip", design.transform, font, "", 30, new Color(1f, 1f, 1f, 0.85f));
            Place(empty, 309, 400, 922, 60);
            empty.SetActive(false);

            var refresh = MakeArtButton("BtnRefresh", design.transform, Load("btn_join_all"), 0, 0, 10, 10);
            refresh.SetActive(false);

            // ---- 对话框（默认隐藏，Hall.lua 点加入时打开）----
            Sprite dlgBg = A("Assets/NiuMa/Game/Guandan/Common/dialog_bg.png");
            Sprite white = A("Assets/NiuMa/Game/Common/ui_white.png");
            MakeDialog("DlgCreate", design.transform, dlgBg, white, font, "创建房间",
                "点击场次卡片即可按对应底分建房。");
            MakeDialog("DlgJoin", design.transform, dlgBg, white, font, "加入房间",
                "请输入房号加入（待接入输入面板）。");

            // ---- 保存 ----
            Directory.CreateDirectory(Path.GetDirectoryName(PREFAB));
            PrefabUtility.SaveAsPrefabAsset(root, PREFAB);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[LLHall] Landlord Hall 生成完成 -> " + PREFAB);
        }

        // ================= 工具 =================

        private static Sprite A(string path)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp == null) Debug.LogWarning("[LLHall] 素材缺失: " + path);
            return sp;
        }

        private static Sprite Load(string name) { return A(ART + name + ".png"); }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        /// <summary>按 PSD 坐标摆放：pivot(0,1)+anchor(0,1)，anchoredPosition=(x,-y)</summary>
        private static void Place(GameObject go, float x, float y, float w, float h)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x, -y);
        }

        private static GameObject MakeImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = Image.Type.Simple;
            img.preserveAspect = false;
            img.raycastTarget = false;
            return go;
        }

        /// <summary>
        /// 拼一个场次卡：底框 + 图标 + 场次名 + 底分图 + 在线人数文字（默认「在线 —」）。
        /// 事件挂在底框上，整张卡都可点。
        /// </summary>
        private static void MakeTierCard(string name, Transform parent, int lv, Font font,
            float fx, float fy, float fw, float fh,
            float ix, float iy, float iw, float ih,
            float nx, float ny, float nw, float nh,
            float sx, float sy, float sw, float sh,
            float ox, float oy, float ow, float oh)
        {
            var card = MakeImage(name, parent, Load("room_lv" + lv + "_frame"), Color.white);
            card.GetComponent<Image>().raycastTarget = true;
            card.AddComponent<Button>();
            Place(card, fx, fy, fw, fh);

            var icon = MakeImage("Icon", card.transform, Load("room_lv" + lv + "_icon"), Color.white);
            // 子节点用卡内相对坐标：卡左上角为原点
            PlaceRel(icon, ix - fx, iy - fy, iw, ih);

            var label = MakeImage("Name", card.transform, Load("room_lv" + lv + "_name"), Color.white);
            PlaceRel(label, nx - fx, ny - fy, nw, nh);

            var score = MakeImage("Score", card.transform, Load("room_lv" + lv + "_score"), Color.white);
            PlaceRel(score, sx - fx, sy - fy, sw, sh);

            // 在线人数：美术图里是假数字，这里改成可动态更新的文字
            var online = MakeText("Online", card.transform, font, "在线 —", 26, new Color(1f, 1f, 1f, 0.92f));
            PlaceRel(online, ox - fx, oy - fy, ow, oh);
        }

        /// <summary>相对父节点左上角的定位（用于卡片内部件）</summary>
        private static void PlaceRel(GameObject go, float x, float y, float w, float h)
        {
            Place(go, x, y, w, h);
        }

        private static GameObject MakeArtButton(string name, Transform parent, string spriteName,
            float x, float y, float w, float h)
        {
            return MakeArtButton(name, parent, Load(spriteName), x, y, w, h);
        }

        private static GameObject MakeArtButton(string name, Transform parent, Sprite sprite,
            float x, float y, float w, float h)
        {
            var go = MakeImage(name, parent, sprite, Color.white);
            go.GetComponent<Image>().raycastTarget = true;
            go.AddComponent<Button>();
            Place(go, x, y, w, h);
            return go;
        }

        private static GameObject MakeText(string name, Transform parent, Font font, string text, int size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.text = text;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return go;
        }

        private static void MakeDialog(string name, Transform parent, Sprite bg, Sprite white,
            Font font, string title, string body)
        {
            var go = MakeImage(name, parent, bg, Color.white);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(760f, 380f);
            rt.anchoredPosition = Vector2.zero;
            go.GetComponent<Image>().raycastTarget = true;

            var t = MakeText("Title", go.transform, font, title, 38, Color.white);
            var tRt = t.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0f, 1f);
            tRt.anchorMax = new Vector2(1f, 1f);
            tRt.pivot = new Vector2(0.5f, 1f);
            tRt.sizeDelta = new Vector2(-60f, 70f);
            tRt.anchoredPosition = new Vector2(0f, -18f);

            var b = MakeText("Body", go.transform, font, body, 30, new Color(1f, 1f, 1f, 0.9f));
            var bRt = b.GetComponent<RectTransform>();
            bRt.anchorMin = Vector2.zero;
            bRt.anchorMax = Vector2.one;
            bRt.offsetMin = new Vector2(50f, 120f);
            bRt.offsetMax = new Vector2(-50f, -100f);

            var close = MakeImage("BtnClose", go.transform, white, new Color(0.2f, 0.5f, 0.9f, 1f));
            close.GetComponent<Image>().raycastTarget = true;
            close.AddComponent<Button>();
            var cRt = close.GetComponent<RectTransform>();
            cRt.anchorMin = cRt.anchorMax = new Vector2(0.5f, 0f);
            cRt.pivot = new Vector2(0.5f, 0f);
            cRt.sizeDelta = new Vector2(200f, 70f);
            cRt.anchoredPosition = new Vector2(0f, 34f);
            var ct = MakeText("Text", close.transform, font, "关闭", 32, Color.white);
            Stretch(ct.GetComponent<RectTransform>());

            go.SetActive(false);
        }
    }
}
