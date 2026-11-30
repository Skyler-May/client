// 「仿原厂外观」大厅生成器：用厂商原有美术素材重建 4 款搬运游戏的大厅。
//
// 布局（1280x720，与现有 Hall 预制体一致）：
//   Bg(全屏背景) + TopBar(底栏图 + 标题) + Panel(对话框底图，内含 RoomList)
//   + EmptyTip + 底部一排按钮(BtnBack/BtnRefresh/BtnCreate/BtnJoin)
//   + DlgCreate/DlgJoin（占位面板，功能待接）
//
// 节点名必须与 Game/<game>/Hall.lua.txt 的查找保持一致：
//   RoomList、EmptyTip、DlgCreate、DlgJoin、BtnBack、BtnCreate、BtnJoin、BtnRefresh
//
// 用法：
//   Unity.exe -quit -batchmode -projectPath <client> \
//     -executeMethod NiuMa.EditorTools.CardHallBuilder.BuildAll -logFile -
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace NiuMa.EditorTools
{
    public static class CardHallBuilder
    {
        private const string FontPath = "Assets/NiuMa/Font/W120.ttf";
        private const string G = "Assets/NiuMa/Game/GuanDan/";
        private const string M = "Assets/NiuMa/Game/Mahjong/";
        private const string COMMON = "Assets/NiuMa/Common/";

        private const float W = 1280f;
        private const float H = 720f;

        private class HallCfg
        {
            public string Game;        // GameEntry._gameName / 目录名
            public string Title;
            public string BgPath;      // 全屏背景
            public string AccentPath;  // 主按钮图（创建）
        }

        private static readonly HallCfg[] Configs =
        {
            new HallCfg { Game = "Landlord",        Title = "斗 地 主",   BgPath = G + "Hall/bg.png",             AccentPath = G + "Common/button_bg_red.png" },
            new HallCfg { Game = "PaoDeKuai",       Title = "跑 得 快",   BgPath = G + "Hall/bg.png",             AccentPath = G + "Common/button_bg_red.png" },
            new HallCfg { Game = "NiuNiu",          Title = "经 典 牛 牛", BgPath = G + "Hall/bg.png",            AccentPath = G + "Common/button_bg_red.png" },
            new HallCfg { Game = "ZhejiangMahjong", Title = "浙 江 麻 将", BgPath = M + "Hall/CreateRoom/create_bg.png",     AccentPath = M + "Hall/BtnCreateRoom.png" },
        };

        [MenuItem("NiuMa/Build Card Game Halls (仿原厂)")]
        public static void BuildAll()
        {
            var sb = new StringBuilder();
            Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            if (font == null) Debug.LogWarning("[HallBuilder] 缺少字体 " + FontPath);

            Texture bg = null;
            Sprite bar = null, panel = null, btn = null, btnAccent = null, white = null;
            panel = Load(COMMON + "white_bg.png");     // 兜底
            bar = Load(G + "Common/bottom_bar.png");
            btn = Load(G + "Common/button_bottom.png");
            white = Load("Assets/NiuMa/Game/Common/ui_white.png");

            foreach (var cfg in Configs)
            {
                bg = LoadBgTexture(cfg.BgPath);
                if (bg == null) Debug.LogWarning("[HallBuilder] 背景缺失: " + cfg.BgPath);
                btnAccent = Load(cfg.AccentPath);
                Sprite dlgBg = Load(G + "Common/dialog_bg.png");
                Sprite panelBg = Load(G + "Common/dialog_bg1.png") ?? panel;

                var root = new GameObject("Hall", typeof(RectTransform));
                // 【关键】必须挂 LuaBehaviour 并指定脚本，否则大厅 Lua 完全不执行
                // （房间列表不加载、按钮无响应、只有静态美术）
                var lua = root.AddComponent<NiuMa.LuaBehaviour>();
                lua._luaScript = "Game." + cfg.Game + ".Hall";
                // 跟随父容器自适应（不同机型/画布尺寸都合适）
                var rt = root.GetComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;

                // ---- 背景 ----
                var bgGo = MakeRawImage("Bg", root.transform, bg);
                Stretch(bgGo.GetComponent<RectTransform>());

                // ---- 顶部标题条 ----
                var topGo = MakeImage("TopBar", root.transform, bar, Color.white, Image.Type.Simple);
                var topRt = topGo.GetComponent<RectTransform>();
                topRt.anchorMin = new Vector2(0f, 1f);
                topRt.anchorMax = new Vector2(1f, 1f);
                topRt.pivot = new Vector2(0.5f, 1f);
                topRt.anchoredPosition = Vector2.zero;
                topRt.sizeDelta = new Vector2(-80f, 78f);

                var title = MakeText("Title", topGo.transform, font, cfg.Title, 42, Color.white);
                var titleRt = title.GetComponent<RectTransform>();
                titleRt.anchorMin = Vector2.zero;
                titleRt.anchorMax = Vector2.one;
                titleRt.offsetMin = Vector2.zero;
                titleRt.offsetMax = Vector2.zero;

                // ---- 房间列表容器 ----
                var panelGo = MakeImage("Panel", root.transform, panelBg, new Color(0.08f, 0.12f, 0.22f, 0.88f), Image.Type.Sliced);
                var panelRt = panelGo.GetComponent<RectTransform>();
                panelRt.anchorMin = Vector2.zero;
                panelRt.anchorMax = Vector2.one;
                panelRt.offsetMin = new Vector2(70f, 120f);
                panelRt.offsetMax = new Vector2(-70f, -110f);

                // 注意：RoomList 必须挂在根节点下（Hall.lua 用 transform:Find("RoomList") 直接查），
                // 所以这里不用 Panel 作父节点，只让它的矩形与面板内的列表区重合。
                var listGo = new GameObject("RoomList", typeof(RectTransform));
                listGo.transform.SetParent(root.transform, false);
                var listRt = listGo.GetComponent<RectTransform>();
                listRt.anchorMin = Vector2.zero;
                listRt.anchorMax = Vector2.one;
                listRt.offsetMin = new Vector2(94f, 189f);    // 与面板(70,165)+24 边距对齐
                listRt.offsetMax = new Vector2(-94f, -134f);

                var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
                viewport.transform.SetParent(listGo.transform, false);
                var vpRt = viewport.GetComponent<RectTransform>();
                Stretch(vpRt);

                var content = new GameObject("Content", typeof(RectTransform));
                content.transform.SetParent(viewport.transform, false);
                var cRt = content.GetComponent<RectTransform>();
                cRt.anchorMin = new Vector2(0f, 1f);
                cRt.anchorMax = new Vector2(1f, 1f);
                cRt.pivot = new Vector2(0.5f, 1f);
                cRt.anchoredPosition = Vector2.zero;
                cRt.sizeDelta = new Vector2(0f, 0f);
                var vlg = content.AddComponent<VerticalLayoutGroup>();
                vlg.childForceExpandHeight = false;
                vlg.childForceExpandWidth = true;
                vlg.childControlHeight = false;
                vlg.childControlWidth = true;
                vlg.spacing = 12f;
                vlg.padding = new RectOffset(6, 6, 6, 6);
                var fitter = content.AddComponent<ContentSizeFitter>();
                fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

                // ---- 空列表提示 ----
                var empty = MakeText("EmptyTip", root.transform, font, "暂无房间，点右下角「创建」开一桌", 34,
                    new Color(1f, 1f, 1f, 0.85f));
                var emptyRt = empty.GetComponent<RectTransform>();
                emptyRt.anchorMin = emptyRt.anchorMax = new Vector2(0.5f, 0.5f);
                emptyRt.sizeDelta = new Vector2(900f, 60f);
                emptyRt.anchoredPosition = new Vector2(0f, 10f);

                // ---- 底部栏 + 按钮（参考原厂 BottomBar 结构）----
                var barGo = MakeImage("BottomBar", root.transform, bar, Color.white, Image.Type.Simple);
                var barRt = barGo.GetComponent<RectTransform>();
                barRt.anchorMin = new Vector2(0f, 0f);
                barRt.anchorMax = new Vector2(1f, 0f);
                barRt.pivot = new Vector2(0.5f, 0f);
                barRt.sizeDelta = new Vector2(-40f, 100f);
                barRt.anchoredPosition = new Vector2(0f, 6f);

                MakeButton("BtnBack", barGo.transform, btn, white, font, "返回", new Vector2(0f, 0.5f), new Vector2(20f, 0f), new Vector2(150f, 66f), false);
                MakeButton("BtnRefresh", barGo.transform, btn, white, font, "刷新", new Vector2(0f, 0.5f), new Vector2(190f, 0f), new Vector2(150f, 66f), false);
                MakeButton("BtnJoin", barGo.transform, btn, white, font, "加入", new Vector2(1f, 0.5f), new Vector2(-190f, 0f), new Vector2(150f, 66f), true);
                MakeButton("BtnCreate", barGo.transform, btnAccent ?? btn, white, font, "创建", new Vector2(1f, 0.5f), new Vector2(-20f, 0f), new Vector2(150f, 66f), true);

                // ---- 占位对话框 ----
                MakeDialog("DlgCreate", root.transform, dlgBg, white, font, "创建房间（待接入）",
                    "当前请从房间列表直接进入公开房。\n创建房间的玩法参数面板尚未接入。");
                MakeDialog("DlgJoin", root.transform, dlgBg, white, font, "加入房间（待接入）",
                    "当前请从房间列表点击「进入」。\n按房号加入的输入面板尚未接入。");

                Save(root, "Assets/NiuMa/Resources/Prefabs/Game/" + cfg.Game + "/Hall.prefab");
                sb.AppendLine("[HallBuilder] " + cfg.Game + " ok");
            }

            Debug.Log(sb.ToString());
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        /// <summary>背景图可能是 Texture(Default) 也可能是 Sprite，两种都兼容</summary>
        private static Texture LoadBgTexture(string path)
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex != null) return tex;
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp != null) return sp.texture;
            Debug.LogWarning("[HallBuilder] 背景缺失: " + path);
            return null;
        }
        private static Sprite Load(string path)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (s == null) Debug.LogWarning("[HallBuilder] 素材缺失: " + path);
            return s;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static GameObject MakeRawImage(string name, Transform parent, Texture tex)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<RawImage>();
            img.texture = tex;
            img.color = Color.white;
            img.raycastTarget = false;
            return go;
        }
        private static GameObject MakeImage(string name, Transform parent, Sprite sprite, Color color, Image.Type type)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = type;
            if (sprite != null && type == Image.Type.Sliced) img.pixelsPerUnitMultiplier = 1f;
            img.raycastTarget = false;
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

        private static void MakeButton(string name, Transform parent, Sprite bg, Sprite white,
            Font font, string label, Vector2 anchor, Vector2 pos, Vector2 size, bool rightSide)
        {
            var go = MakeImage(name, parent, bg, Color.white, Image.Type.Sliced);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = rightSide ? new Vector2(1f, 0.5f) : new Vector2(0f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            go.GetComponent<Image>().raycastTarget = true;
            go.AddComponent<Button>();

            var t = MakeText("Text", go.transform, font, label, 32, Color.white);
            Stretch(t.GetComponent<RectTransform>());
        }

        private static void MakeDialog(string name, Transform parent, Sprite bg, Sprite white,
            Font font, string title, string body)
        {
            var go = MakeImage(name, parent, bg, new Color(1f, 1f, 1f, 1f), Image.Type.Sliced);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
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
            bRt.anchorMin = new Vector2(0f, 0f);
            bRt.anchorMax = new Vector2(1f, 1f);
            bRt.offsetMin = new Vector2(50f, 120f);
            bRt.offsetMax = new Vector2(-50f, -100f);

            MakeButton("BtnClose", go.transform, white, white, font, "关闭", new Vector2(0.5f, 0f), new Vector2(0f, 34f), new Vector2(200f, 70f), false);

            // 默认隐藏；Hall.lua 里点「创建/加入」才 SetActive(true)
            go.SetActive(false);
        }

        private static void Save(GameObject go, string path)
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
        }
    }
}
