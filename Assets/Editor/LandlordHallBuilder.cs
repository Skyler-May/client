// 斗地主大厅生成器（V2 美术版 · 文字独立为 Text）
//
// 设计稿：C:\Users\71081\Desktop\vendor美术\blandlord\ddz_hall\斗地主大厅_可编辑.psd（1280x720）
// 图片：Assets/NiuMa/Game/Landlord/Hall/
// 文字：PSD 里的 type 层已切出坐标与字号，这里用 Unity Text 渲染，
//       以后改文案/换字体不用重新切图。
//
// 布局策略（和 V1 相同，真机验证过）：
//   厂商 Canvas 是 ScreenSpaceCamera、参考 1600x900，相机可视区域比画布小，
//   所以所有元素都以「画布中心」为基准摆放，贴边元素再留 SAFE 内缩。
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
        private const float TOP_INSET = 70f;

        private static Font _font;

        [MenuItem("NiuMa/Build Landlord Hall (美术大厅 V2)")]
        public static void Build()
        {
            _font = AssetDatabase.LoadAssetAtPath<Font>(FONT);
            if (_font == null) Debug.LogWarning("[LLHall] 缺少字体 " + FONT);

            var root = new GameObject("Hall", typeof(RectTransform));
            var rootRt = root.GetComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.one;
            rootRt.offsetMin = Vector2.zero;
            rootRt.offsetMax = Vector2.zero;
            root.AddComponent<NiuMa.LuaBehaviour>()._luaScript = "Game.Landlord.Hall";

            var design = new GameObject("Design", typeof(RectTransform));
            design.transform.SetParent(root.transform, false);
            Stretch(design.GetComponent<RectTransform>());

            // 背景铺满，并开启 raycastTarget：
            // 否则点大厅空白处会穿透到下面厂商项目级大厅的按钮（真机上会弹「下载地址复制成功」）
            var bgGo = MakeImage("Bg", design.transform, Load("hall_bg"), Color.white);
            bgGo.GetComponent<Image>().raycastTarget = true;
            Stretch(bgGo.GetComponent<RectTransform>());

            // Logo
            PlaceTopCenter(MakeImage("Logo", design.transform, Load("hall_logo"), Color.white), 23f, 497f, 155f);

            // 玩法页签（底框 + 图标 + 文字）
            MakeTextButton("BtnMode0", design.transform, "mode_classic", "经典", 36f, 224f, 258f, 89f, 67f, 239f, 60f, 60f, 152f, 253f, 67f, 33f, 35);
            MakeTextButton("BtnMode1", design.transform, "mode_laizi", "天地癞子", 36f, 326f, 258f, 89f, 67f, 344f, 55f, 56f, 128f, 353f, 137f, 33f, 35);
            MakeTextButton("BtnMode2", design.transform, "mode_noshuffle", "不洗牌", 36f, 426f, 258f, 89f, 68f, 444f, 54f, 56f, 139f, 454f, 102f, 33f, 35);

            // 场次卡
            var glow = MakeImage("Glow", design.transform, Load("room4_glow"), Color.white);
            PlaceCenterTop(glow, 982f, 198f, 265f, 367f);

            MakeRoomCard(design.transform, "Rm1", 1, 309f, 216f, 214f, 331f, 352f, 241f, 127f, 75f,
                344f, 324f, 145f, 46f, 49, "初级场", 385f, 427f, 63f, 24f, 25, "底分 1",
                352f, 472f, 42f, 42f, 410f, 482f, 63f, 21f, 22);
            MakeRoomCard(design.transform, "Rm2", 2, 535f, 216f, 217f, 331f, 583f, 244f, 121f, 70f,
                576f, 326f, 144f, 46f, 49, "中级场", 606f, 426f, 79f, 24f, 25, "底分 10",
                573f, 473f, 39f, 41f, 622f, 482f, 92f, 21f, 22);
            MakeRoomCard(design.transform, "Rm3", 3, 764f, 216f, 221f, 331f, 816f, 240f, 120f, 78f,
                803f, 325f, 147f, 47f, 49, "高级场", 833f, 427f, 93f, 24f, 25, "底分 100",
                808f, 472f, 36f, 42f, 852f, 483f, 84f, 21f, 22);
            MakeRoomCard(design.transform, "Rm4", 4, 998f, 214f, 233f, 335f, 1039f, 264f, 152f, 56f,
                1041f, 326f, 148f, 46f, 49, "顶级场", 1063f, 427f, 107f, 24f, 25, "底分 1000",
                1032f, 473f, 36f, 42f, 1083f, 487f, 117f, 21f, 22);

            var crown = MakeImage("Crown", design.transform, Load("room4_crown"), Color.white);
            PlaceCenterTop(crown, 1058f, 167f, 110f, 81f);

            // 底部按钮
            MakeTextButton("BtnBack", design.transform, "btn_back", "返回", 44f, 584f, 238f, 83f, 78f, 602f, 52f, 49f, 157f, 610f, 66f, 31f, 35);
            MakeTextButton("BtnJoin", design.transform, "btn_join", "加 入", 740f, 583f, 241f, 83f, 775f, 600f, 52f, 51f, 849f, 609f, 77f, 33f, 35);
            MakeTextButton("BtnCreate", design.transform, "btn_create", "创 建", 1001f, 584f, 234f, 83f, 1040f, 602f, 55f, 50f, 1105f, 609f, 79f, 33f, 35);

            // 兼容旧逻辑的空节点
            var listGo = new GameObject("RoomList", typeof(RectTransform));
            listGo.transform.SetParent(design.transform, false);
            var listRt = listGo.GetComponent<RectTransform>();
            listRt.anchorMin = listRt.anchorMax = new Vector2(0.5f, 0.5f);
            listRt.pivot = new Vector2(0.5f, 1f);
            listRt.sizeDelta = new Vector2(922f, 333f);
            listRt.anchoredPosition = new Vector2(0f, DESIGN_H / 2f - 216f);

            var empty = MakeText("EmptyTip", design.transform, "", 30, Color.white);
            var eRt = empty.GetComponent<RectTransform>();
            eRt.anchorMin = eRt.anchorMax = new Vector2(0.5f, 0.5f);
            eRt.sizeDelta = new Vector2(900f, 60f);
            empty.SetActive(false);

            Sprite dlgBg = A("Assets/NiuMa/Game/Guandan/Common/dialog_bg.png");
            Sprite white = A("Assets/NiuMa/Game/Common/ui_white.png");
            MakeDialog("DlgCreate", design.transform, dlgBg, white, "创建房间", "点击场次卡片即可按对应底分建房。");
            MakeDialog("DlgJoin", design.transform, dlgBg, white, "加入房间", "请输入房号加入（待接入输入面板）。");

            // 隐藏的兼容节点
            var refresh = MakeImage("BtnRefresh", design.transform, white, new Color(1, 1, 1, 0));
            refresh.AddComponent<Button>();
            refresh.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 10f);
            refresh.SetActive(false);

            Directory.CreateDirectory(Path.GetDirectoryName(PREFAB));
            PrefabUtility.SaveAsPrefabAsset(root, PREFAB);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[LLHall] Landlord Hall V2 生成完成 -> " + PREFAB);
        }

        // ============ 元素构造 ============

        private static void MakeRoomCard(Transform design, string name, int lv,
            float fx, float fy, float fw, float fh,
            float ix, float iy, float iw, float ih,
            float nx, float ny, float nw, float nh, int nSize, string nText,
            float sx, float sy, float sw, float sh, int sSize, string sText,
            float oxi, float oyi, float owi, float ohi,
            float ox, float oy, float ow, float oh, int oSize)
        {
            var card = MakeImage(name, design, Load("room" + lv + "_frame"), Color.white);
            card.GetComponent<Image>().raycastTarget = true;
            card.AddComponent<Button>();
            PlaceCenterTop(card, fx, fy, fw, fh, true);
            var parent = card.transform;

            PlaceRel(MakeImage("Icon", parent, Load("room" + lv + "_icon"), Color.white), ix - fx, iy - fy, iw, ih);
            PlaceRel(MakeText("Name", parent, nText, nSize, Color.white), nx - fx, ny - fy, nw, nh);
            PlaceRel(MakeText("Score", parent, sText, sSize, new Color(1f, 1f, 1f, 0.95f)), sx - fx, sy - fy, sw, sh);
            PlaceRel(MakeImage("OnlineIcon", parent, Load("room" + lv + "_online_icon"), Color.white), oxi - fx, oyi - fy, owi, ohi);
            PlaceRel(MakeText("Online", parent, "在线 —", oSize, new Color(1f, 1f, 1f, 0.9f)), ox - fx, oy - fy, ow, oh);
        }

        private static void MakeTextButton(string name, Transform parent, string artPrefix, string label,
            float fx, float fy, float fw, float fh,
            float ix, float iy, float iw, float ih,
            float tx, float ty, float tw, float th, int tSize)
        {
            var go = MakeImage(name, parent, Load(artPrefix + "_frame"), Color.white);
            go.GetComponent<Image>().raycastTarget = true;
            go.AddComponent<Button>();
            PlaceCenterTop(go, fx, fy, fw, fh, true);
            var parentT = go.transform;
            PlaceRel(MakeImage("Icon", parentT, Load(artPrefix + "_icon"), Color.white), ix - fx, iy - fy, iw, ih);
            PlaceRel(MakeText("Text", parentT, label, tSize, Color.white), tx - fx, ty - fy, tw, th);
        }

        // ============ 摆放（全部以画布中心为基准）============

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void PlaceTopCenter(GameObject go, float yTop, float w, float h)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(0f, DESIGN_H / 2f - TOP_INSET - yTop - h / 2f);
        }

        /// <summary>设计稿坐标（左上角）→ 画布中心基准；own=true 时给已存在父节点的元素用</summary>
        private static void PlaceCenterTop(GameObject go, float x, float y, float w, float h, bool own = false)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x + w / 2f - DESIGN_W / 2f, DESIGN_H / 2f - y);
        }

        private static void PlaceRel(GameObject go, float x, float y, float w, float h)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x, -y);
        }

        // ============ 基础件 ============

        private static Sprite A(string path)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp == null) Debug.LogWarning("[LLHall] 素材缺失: " + path);
            return sp;
        }

        private static Sprite Load(string name) { return A(ART + name + ".png"); }

        private static GameObject MakeImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            if (parent != null) go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = Image.Type.Simple;
            img.preserveAspect = false;
            img.raycastTarget = false;
            return go;
        }

        private static GameObject MakeText(string name, Transform parent, string text, int size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            if (parent != null) go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.font = _font;
            t.fontSize = size;
            t.color = color;
            t.text = text;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return go;
        }

        private static void MakeDialog(string name, Transform parent, Sprite bg, Sprite white, string title, string body)
        {
            var go = MakeImage(name, parent, bg, Color.white);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(760f, 380f);
            rt.anchoredPosition = Vector2.zero;
            go.GetComponent<Image>().raycastTarget = true;

            var t = MakeText("Title", go.transform, title, 38, Color.white);
            var tRt = t.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0f, 1f);
            tRt.anchorMax = new Vector2(1f, 1f);
            tRt.pivot = new Vector2(0.5f, 1f);
            tRt.sizeDelta = new Vector2(-60f, 70f);
            tRt.anchoredPosition = new Vector2(0f, -18f);

            var b = MakeText("Body", go.transform, body, 30, new Color(1f, 1f, 1f, 0.9f));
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
            var ct = MakeText("Text", close.transform, "关闭", 32, Color.white);
            Stretch(ct.GetComponent<RectTransform>());

            go.SetActive(false);
        }
    }
}
