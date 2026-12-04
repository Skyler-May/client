// 斗地主大厅生成器（美术版 · 自适应布局）
//
// 设计稿：C:\Users\71081\Desktop\vendor美术ui\blandlord\斗地主大厅.psd
// 画布：1280 x 720，元素坐标来自同目录「图层坐标.csv」
// 图片：Assets/NiuMa/Game/Landlord/Hall/（命名与坐标对照见该目录 README.md）
//
// 为什么不用固定坐标：
//   厂商客户端的 CanvasScaler 参考分辨率是 1600x900，而我们的设计稿是 1280x720。
//   如果整块按 1280x720 固定摆放，两侧会露出厂商大厅背景（真机已验证）。
//   所以这里改成「按设计稿坐标换算成锚点」：
//     Logo   → 顶部居中
//     页签   → 左侧垂直居中
//     场次卡 → 水平居中、顶部对齐设计稿的卡片顶
//     按钮   → 贴底（返回靠左、加入/创建靠右）
//   这样在 1600x900、20:9 等各种比例下都不会露出底图，也不会被裁掉。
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

        // 设计稿尺寸（只用于把 PSD 坐标换算成锚点偏移，不再当作实际尺寸）
        private const float DESIGN_W = 1280f;
        private const float DESIGN_H = 720f;
        // 厂商相机把画布上下/左右裁掉一部分（真机与 20:9 截图都验证过），
        // 所有贴边元素再往里收这么多，避免被裁。
        private const float TOP_INSET = 70f;   // 只有顶部需要内缩（Logo 会被相机切）

        [MenuItem("NiuMa/Build Landlord Hall (美术大厅)")]
        public static void Build()
        {
            Font font = AssetDatabase.LoadAssetAtPath<Font>(FONT);
            if (font == null) Debug.LogWarning("[LLHall] 缺少字体 " + FONT);

            var root = new GameObject("Hall", typeof(RectTransform));
            var rootRt = root.GetComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.one;
            rootRt.offsetMin = Vector2.zero;
            rootRt.offsetMax = Vector2.zero;

            var lua = root.AddComponent<NiuMa.LuaBehaviour>();
            lua._luaScript = "Game.Landlord.Hall";

            // 设计层：撑满整个父容器
            var design = new GameObject("Design", typeof(RectTransform));
            design.transform.SetParent(root.transform, false);
            Stretch(design.GetComponent<RectTransform>());

            // ---- 背景：铺满 ----
            var bg = MakeImage("Bg", design.transform, Load("hall_bg"), Color.white);
            Stretch(bg.GetComponent<RectTransform>());

            // ---- 标题 Logo：顶部居中（设计稿 y=23）----
            PlaceTopCenter(MakeImage("Logo", design.transform, Load("hall_logo"), Color.white), 23f, 497f, 155f);

            // ---- 玩法页签：左侧垂直居中（设计稿 x=36，中心 y=268/370/470）----
            PlaceLeftCenter(MakeArtButton("BtnMode0", design.transform, "mode_classic_all", 258f, 89f), 36f, 224f, 258f, 89f);
            PlaceLeftCenter(MakeArtButton("BtnMode1", design.transform, "mode_laizi_all", 258f, 89f), 36f, 326f, 258f, 89f);
            PlaceLeftCenter(MakeArtButton("BtnMode2", design.transform, "mode_noshuffle_all", 258f, 89f), 36f, 426f, 258f, 89f);

            // ---- 场次卡：以设计稿中心为基准水平居中，顶部对齐设计稿 ----
            // 顶级场的外发光要在卡片下层
            var glow = MakeImage("Glow", design.transform, Load("room_lv4_glow"), Color.white);
            PlaceCenterTop(glow, 982f, 198f, 265f, 367f);

            MakeTierCard("Rm1", design.transform, 1, font, 309f, 216f, 214f, 331f,
                352f, 241f, 127f, 75f, 338f, 320f, 155f, 59f, 376f, 424f, 80f, 35f, 352f, 472f, 131f, 42f);
            MakeTierCard("Rm2", design.transform, 2, font, 535f, 216f, 217f, 331f,
                583f, 244f, 121f, 70f, 569f, 320f, 155f, 59f, 595f, 424f, 100f, 35f, 573f, 473f, 147f, 41f);
            MakeTierCard("Rm3", design.transform, 3, font, 764f, 216f, 221f, 331f,
                816f, 240f, 120f, 78f, 800f, 320f, 158f, 59f, 823f, 423f, 113f, 36f, 808f, 472f, 138f, 42f);
            MakeTierCard("Rm4", design.transform, 4, font, 998f, 214f, 233f, 335f,
                1039f, 264f, 152f, 56f, 1031f, 319f, 171f, 62f, 1050f, 424f, 133f, 35f, 1032f, 473f, 174f, 42f);

            // 皇冠在卡片上层
            var crown = MakeImage("Crown", design.transform, Load("room_lv4_crown"), Color.white);
            PlaceCenterTop(crown, 1058f, 167f, 110f, 81f);

            // ---- 底部按钮：贴底（返回靠左，加入/创建靠右）----
            PlaceBottomLeft(MakeArtButton("BtnBack", design.transform, "btn_back_all", 238f, 83f), 44f, 584f, 238f, 83f);
            PlaceBottomRight(MakeArtButton("BtnJoin", design.transform, "btn_join_all", 241f, 83f), 299f, 583f, 241f, 83f);
            PlaceBottomRight(MakeArtButton("BtnCreate", design.transform, "btn_create_all", 234f, 83f), 45f, 584f, 234f, 83f);

            // ---- 兼容旧逻辑的空节点 ----
            var listGo = new GameObject("RoomList", typeof(RectTransform));
            listGo.transform.SetParent(design.transform, false);
            var listRt = listGo.GetComponent<RectTransform>();
            listRt.anchorMin = listRt.anchorMax = new Vector2(0.5f, 0.5f);
            listRt.pivot = new Vector2(0.5f, 1f);
            listRt.sizeDelta = new Vector2(922f, 333f);
            listRt.anchoredPosition = new Vector2(0f, DESIGN_H / 2f - 216f);

            var empty = MakeText("EmptyTip", design.transform, font, "", 30, new Color(1f, 1f, 1f, 0.85f));
            var eRt = empty.GetComponent<RectTransform>();
            eRt.anchorMin = eRt.anchorMax = new Vector2(0.5f, 0.5f);
            eRt.sizeDelta = new Vector2(900f, 60f);
            empty.SetActive(false);

            var refresh = MakeArtButton("BtnRefresh", design.transform, Load("btn_join_all"), 10f, 10f);
            refresh.SetActive(false);

            Sprite dlgBg = A("Assets/NiuMa/Game/Guandan/Common/dialog_bg.png");
            Sprite white = A("Assets/NiuMa/Game/Common/ui_white.png");
            MakeDialog("DlgCreate", design.transform, dlgBg, white, font, "创建房间",
                "点击场次卡片即可按对应底分建房。");
            MakeDialog("DlgJoin", design.transform, dlgBg, white, font, "加入房间",
                "请输入房号加入（待接入输入面板）。");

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

        /// <summary>
        /// 顶部居中：yTop 为距设计稿顶部的像素。
        /// 注意：全部以「画布中心」为基准，而不是锚到画布边缘 ——
        /// 厂商 Canvas 是 ScreenSpaceCamera，相机可视区域比画布逻辑尺寸小，
        /// 锚边缘的元素会被裁到画面外（真机验证过 Logo/按钮消失）。
        /// </summary>
        private static void PlaceTopCenter(GameObject go, float yTop, float w, float h)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(0f, DESIGN_H / 2f - TOP_INSET - yTop - h / 2f);
        }

        /// <summary>以设计稿中心为基准：x,y 是元素左上角的设计稿坐标</summary>
        private static void PlaceCenterTop(GameObject go, float x, float y, float w, float h)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x + w / 2f - DESIGN_W / 2f, DESIGN_H / 2f - y);
        }

        /// <summary>左侧垂直居中：x,y 是元素左上角的设计稿坐标</summary>
        private static void PlaceLeftCenter(GameObject go, float x, float y, float w, float h)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x - DESIGN_W / 2f, DESIGN_H / 2f - (y + h / 2f));
        }

        /// <summary>贴底靠左：x,y 是设计稿坐标</summary>
        private static void PlaceBottomLeft(GameObject go, float x, float y, float w, float h)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0f, 0f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x - DESIGN_W / 2f, DESIGN_H / 2f - y - h);
        }

        /// <summary>贴底靠右：rightGap 为距右边缘，y 是设计稿坐标</summary>
        private static void PlaceBottomRight(GameObject go, float rightGap, float y, float w, float h)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(1f, 0f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(DESIGN_W / 2f - rightGap, DESIGN_H / 2f - y - h);
        }

        /// <summary>卡片内部件：相对卡片左上角</summary>
        private static void PlaceRel(GameObject go, float x, float y, float w, float h)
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
        /// 拼一个场次卡：底框 + 图标 + 场次名 + 底分图 + 「在线 —」文字。
        /// 卡片本身按「水平居中 + 顶部对齐设计稿」摆放，内部件用设计稿绝对坐标换算成相对卡片的位置。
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
            PlaceCenterTop(card, fx, fy, fw, fh);

            var icon = MakeImage("Icon", card.transform, Load("room_lv" + lv + "_icon"), Color.white);
            PlaceRel(icon, ix - fx, iy - fy, iw, ih);

            var label = MakeImage("Name", card.transform, Load("room_lv" + lv + "_name"), Color.white);
            PlaceRel(label, nx - fx, ny - fy, nw, nh);

            var score = MakeImage("Score", card.transform, Load("room_lv" + lv + "_score"), Color.white);
            PlaceRel(score, sx - fx, sy - fy, sw, sh);

            // 在线人数：美术图里是假数字，这里换成可动态更新的文字
            var online = MakeText("Online", card.transform, font, "在线 —", 26, new Color(1f, 1f, 1f, 0.92f));
            PlaceRel(online, ox - fx, oy - fy, ow, oh);
        }

        private static GameObject MakeArtButton(string name, Transform parent, string spriteName, float w, float h)
        {
            return MakeArtButton(name, parent, Load(spriteName), w, h);
        }

        private static GameObject MakeArtButton(string name, Transform parent, Sprite sprite, float w, float h)
        {
            var go = MakeImage(name, parent, sprite, Color.white);
            go.GetComponent<Image>().raycastTarget = true;
            go.AddComponent<Button>();
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(w, h);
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
