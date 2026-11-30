// 通用棋牌 UI 预制体生成器（占位美术，正式素材后续替换）
//
// 背景：仓库里 LandlordPrefabBuilder 证明了「代码生成预制体」这条路线可行且可评审。
// 网狐移植过来的几款（跑得快/经典牛牛/浙江麻将）缺 Unity 端 UI，本脚本按同一套结构
// 批量生成 Hall / Room / RoomItem，节点命名与斗地主保持一致，便于复用同一批 Lua 绑定逻辑。
//
// 用法（命令行）：
//   Unity.exe -quit -batchmode -projectPath <client> \
//     -executeMethod NiuMa.EditorTools.CardGamePrefabBuilder.BuildAll -logFile -
//
// 产出：Assets/NiuMa/Resources/Prefabs/Game/<Game>/{Hall,Room,RoomItem}.prefab
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace NiuMa.EditorTools
{
    public static class CardGamePrefabBuilder
    {
        private const string CommonSpriteDir = "Assets/NiuMa/Game/Common";
        private const string CommonSpritePath = "Assets/NiuMa/Game/Common/ui_white.png";

        /// <summary>一款游戏的 UI 生成参数</summary>
        private class GameSpec
        {
            public string Key;          // 目录名，如 PaoDeKuai
            public string Title;        // 大厅标题
            public int Seats;           // 座位数（决定 PlayerN 标签数量）
            public bool Tiles;          // true=麻将牌（更宽的方块），false=扑克牌
            public Color Bg;            // 桌面底色
        }

        private static readonly GameSpec[] Specs =
        {
            new GameSpec { Key = "PaoDeKuai",       Title = "跑得快",   Seats = 3, Tiles = false, Bg = new Color(0.05f, 0.22f, 0.16f, 1f) },
            new GameSpec { Key = "NiuNiu",          Title = "经典牛牛", Seats = 5, Tiles = false, Bg = new Color(0.14f, 0.10f, 0.26f, 1f) },
            new GameSpec { Key = "ZhejiangMahjong", Title = "浙江麻将", Seats = 4, Tiles = true,  Bg = new Color(0.06f, 0.20f, 0.20f, 1f) },
        };

        private static string OutDir(GameSpec spec)
        {
            return "Assets/NiuMa/Resources/Prefabs/Game/" + spec.Key;
        }

        [MenuItem("NiuMa/Build Card Game Prefabs (PaoDeKuai/NiuNiu/ZhejiangMahjong)")]
        public static void BuildAll()
        {
            EnsureCommonSprite();
            foreach (GameSpec spec in Specs)
            {
                Directory.CreateDirectory(OutDir(spec));
                BuildHall(spec);
                BuildRoom(spec);
                BuildRoomItem(spec);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[CardGamePrefabBuilder] done, games=" + Specs.Length);
        }

        // ---------- 资源 ----------

        private static void EnsureCommonSprite()
        {
            string full = Path.Combine(Application.dataPath, "../" + CommonSpritePath).Replace("\\", "/");
            if (!File.Exists(full))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(full));
                var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                var px = new Color32[16];
                for (int i = 0; i < px.Length; i++)
                    px[i] = new Color32(255, 255, 255, 255);
                tex.SetPixels32(px);
                tex.Apply();
                File.WriteAllBytes(full, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(CommonSpritePath, ImportAssetOptions.ForceUpdate);
            }
            var importer = (TextureImporter)AssetImporter.GetAtPath(CommonSpritePath);
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.SaveAndReimport();
            }
        }

        private static Sprite WhiteSprite()
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(CommonSpritePath);
        }

        private const string ProjectFontPath = "Assets/NiuMa/Font/W120.ttf";

        private static Font UiFont()
        {
            // 必须用项目自带的中文字体：内置 LegacyRuntime/Arial 在 WebGL 下没有中文字形，
            // 生成的界面会只剩色块、看不到任何文字。
            Font f = AssetDatabase.LoadAssetAtPath<Font>(ProjectFontPath);
            if (f != null)
                return f;
            f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null)
                f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }

        // ---------- 基础控件 ----------

        private static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            return rt;
        }

        private static RectTransform Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        private static Image Panel(string name, Transform parent, Color color)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = WhiteSprite();
            img.type = Image.Type.Sliced;
            img.color = color;
            return img;
        }

        private static Text Label(string name, Transform parent, string text, int size, Color color)
        {
            var rt = Rect(name, parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = UiFont();
            t.fontSize = size;
            t.text = text;
            t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            return t;
        }

        private static Button Btn(string name, Transform parent, string text, Color bg, Vector2 pos, Vector2 size)
        {
            var img = Panel(name, parent, bg);
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var btn = img.gameObject.AddComponent<Button>();
            var lbl = Label("Text", img.transform, text, 26, Color.white);
            var lrt = lbl.rectTransform;
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            return btn;
        }

        // ---------- 大厅 ----------

        private static void BuildHall(GameSpec spec)
        {
            var root = Rect("Hall", null);
            root.gameObject.AddComponent<CanvasGroup>();
            Stretch(root);
            root.sizeDelta = new Vector2(1280, 720);

            Stretch(Panel("Bg", root, spec.Bg).rectTransform);

            var title = Label("Title", root, spec.Title, 48, new Color(1f, 0.82f, 0.32f, 1f));
            var trt = title.rectTransform;
            trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 1f);
            trt.pivot = new Vector2(0.5f, 1f);
            trt.anchoredPosition = new Vector2(0, -40);
            trt.sizeDelta = new Vector2(600, 60);

            Btn("BtnBack", root, "返回", new Color(0.25f, 0.25f, 0.25f, 1f), new Vector2(-520, 290), new Vector2(140, 56));
            Btn("BtnRefresh", root, "刷新", new Color(0.25f, 0.45f, 0.35f, 1f), new Vector2(120, 290), new Vector2(140, 56));
            Btn("BtnCreate", root, "创建房间", new Color(0.82f, 0.55f, 0.13f, 1f), new Vector2(300, 290), new Vector2(160, 56));
            Btn("BtnJoin", root, "加入房间", new Color(0.20f, 0.45f, 0.75f, 1f), new Vector2(490, 290), new Vector2(180, 56));

            var listRt = Rect("RoomList", root);
            listRt.anchorMin = listRt.anchorMax = new Vector2(0.5f, 0.5f);
            listRt.pivot = new Vector2(0.5f, 0.5f);
            listRt.anchoredPosition = new Vector2(0, -40);
            listRt.sizeDelta = new Vector2(900, 420);
            var scroll = listRt.gameObject.AddComponent<ScrollRect>();
            var viewport = Stretch(Panel("Viewport", listRt, new Color(0, 0, 0, 0.25f)).rectTransform);
            var content = Rect("Content", viewport);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;
            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.childForceExpandHeight = false;
            vlg.childControlHeight = true;
            vlg.childControlWidth = true;
            vlg.spacing = 8;
            vlg.padding = new RectOffset(8, 8, 8, 8);
            var csf = content.gameObject.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = content;
            scroll.viewport = viewport;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 30;

            var empty = Label("EmptyTip", root, "暂无房间，点「刷新」试试", 26, new Color(1, 1, 1, 0.6f));
            var ert = empty.rectTransform;
            ert.anchorMin = ert.anchorMax = new Vector2(0.5f, 0.5f);
            ert.anchoredPosition = new Vector2(0, -40);
            ert.sizeDelta = new Vector2(600, 40);

            BuildDialog("DlgCreate", root, "创建房间");
            BuildDialog("DlgJoin", root, "加入房间");

            PrefabUtility.SaveAsPrefabAsset(root.gameObject, OutDir(spec) + "/Hall.prefab");
            Object.DestroyImmediate(root.gameObject);
            Debug.Log("[CardGamePrefabBuilder] " + spec.Key + " Hall.prefab created");
        }

        private static void BuildDialog(string name, Transform parent, string title)
        {
            var rt = Rect(name, parent);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(520, 360);
            var bg = rt.gameObject.AddComponent<Image>();
            bg.sprite = WhiteSprite();
            bg.color = new Color(0.1f, 0.12f, 0.14f, 0.95f);

            var lbl = Label("Title", rt, title, 32, Color.white);
            var lrt = lbl.rectTransform;
            lrt.anchorMin = lrt.anchorMax = new Vector2(0.5f, 1f);
            lrt.pivot = new Vector2(0.5f, 1f);
            lrt.anchoredPosition = new Vector2(0, -16);
            lrt.sizeDelta = new Vector2(400, 44);

            Btn("BtnClose", rt, "关闭", new Color(0.4f, 0.2f, 0.2f, 1f), new Vector2(0, -140), new Vector2(160, 56));
            Btn("BtnOk", rt, "确定", new Color(0.82f, 0.55f, 0.13f, 1f), new Vector2(0, 0), new Vector2(180, 56));
            rt.gameObject.SetActive(false);
        }

        // ---------- 房间列表项 ----------

        private static void BuildRoomItem(GameSpec spec)
        {
            var root = Rect("RoomItem", null);
            root.anchorMin = new Vector2(0, 1);
            root.anchorMax = new Vector2(1, 1);
            root.pivot = new Vector2(0.5f, 1);
            root.sizeDelta = new Vector2(0, 64);
            var bg = root.gameObject.AddComponent<Image>();
            bg.sprite = WhiteSprite();
            bg.color = new Color(0.10f, 0.20f, 0.16f, 0.95f);

            var no = Label("Number", root, "000000", 30, Color.white);
            var nrt = no.rectTransform;
            nrt.anchorMin = nrt.anchorMax = new Vector2(0, 0.5f);
            nrt.pivot = new Vector2(0, 0.5f);
            nrt.anchoredPosition = new Vector2(24, 0);
            nrt.sizeDelta = new Vector2(220, 44);
            no.alignment = TextAnchor.MiddleLeft;

            var meta = Label("Meta", root, "", 22, new Color(1, 1, 1, 0.75f));
            var mrt = meta.rectTransform;
            mrt.anchorMin = mrt.anchorMax = new Vector2(0, 0.5f);
            mrt.pivot = new Vector2(0, 0.5f);
            mrt.anchoredPosition = new Vector2(260, 0);
            mrt.sizeDelta = new Vector2(420, 40);
            meta.alignment = TextAnchor.MiddleLeft;

            var btn = Btn("BtnEnter", root, "进入", new Color(0.82f, 0.55f, 0.13f, 1f), Vector2.zero, new Vector2(120, 44));
            var brt = btn.GetComponent<RectTransform>();
            brt.anchorMin = brt.anchorMax = new Vector2(1, 0.5f);
            brt.pivot = new Vector2(1, 0.5f);
            brt.anchoredPosition = new Vector2(-24, 0);

            PrefabUtility.SaveAsPrefabAsset(root.gameObject, OutDir(spec) + "/RoomItem.prefab");
            Object.DestroyImmediate(root.gameObject);
            Debug.Log("[CardGamePrefabBuilder] " + spec.Key + " RoomItem.prefab created");
        }

        // ---------- 牌桌 ----------

        private static void BuildRoom(GameSpec spec)
        {
            var root = Rect("Room", null);
            Stretch(root);
            root.sizeDelta = new Vector2(1280, 720);

            Stretch(Panel("Bg", root, spec.Bg).rectTransform);

            var info = Label("Info", root, "", 24, Color.white);
            var irt = info.rectTransform;
            irt.anchorMin = irt.anchorMax = new Vector2(0.5f, 1f);
            irt.pivot = new Vector2(0.5f, 1f);
            irt.anchoredPosition = new Vector2(0, -12);
            irt.sizeDelta = new Vector2(900, 40);

            // 座位标签：我 + 其余座位环绕
            for (int i = 0; i < spec.Seats; i++)
            {
                string txt = i == 0 ? "我" : ("座位" + i);
                var p = Label("Player" + i, root, txt, 22, Color.white);
                var prt = p.rectTransform;
                prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 0.5f);
                if (i == 0)
                    prt.anchoredPosition = new Vector2(0, -230);
                else
                {
                    float angle = Mathf.PI * 0.5f + (Mathf.PI * 2f) * i / spec.Seats;
                    prt.anchoredPosition = new Vector2(Mathf.Cos(angle) * 460f, Mathf.Sin(angle) * 250f);
                }
                prt.sizeDelta = new Vector2(180, 40);
            }

            var table = Rect("Table", root);
            table.anchorMin = table.anchorMax = new Vector2(0.5f, 0.5f);
            table.anchoredPosition = new Vector2(0, 40);
            table.sizeDelta = new Vector2(900, 200);

            var hand = Rect("Hand", root);
            hand.anchorMin = hand.anchorMax = new Vector2(0.5f, 0f);
            hand.pivot = new Vector2(0.5f, 0f);
            hand.anchoredPosition = new Vector2(0, 120);
            hand.sizeDelta = new Vector2(1200, 180);
            var hl = hand.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.spacing = 6;
            hl.childControlWidth = false;
            hl.childControlHeight = false;
            hl.childForceExpandWidth = false;
            hl.childForceExpandHeight = false;

            // 手牌模板：Lua 克隆它生成每张牌
            var cardImg = Panel("CardTemplate", root, Color.white);
            var crt = cardImg.rectTransform;
            crt.anchorMin = crt.anchorMax = new Vector2(0.5f, 0f);
            crt.pivot = new Vector2(0.5f, 0f);
            crt.anchoredPosition = new Vector2(0, 240);
            crt.sizeDelta = spec.Tiles ? new Vector2(72, 96) : new Vector2(64, 92);
            var clbl = Label("Text", cardImg.transform, "", 26, new Color(0.1f, 0.1f, 0.1f, 1f));
            var clrt = clbl.rectTransform;
            clrt.anchorMin = Vector2.zero;
            clrt.anchorMax = Vector2.one;
            clrt.offsetMin = Vector2.zero;
            clrt.offsetMax = Vector2.zero;
            cardImg.gameObject.AddComponent<Button>();
            cardImg.gameObject.SetActive(false);

            Btn("BtnPlay", root, "出牌", new Color(0.82f, 0.55f, 0.13f, 1f), new Vector2(-120, -250), new Vector2(180, 60));
            Btn("BtnPass", root, "不出", new Color(0.35f, 0.35f, 0.35f, 1f), new Vector2(80, -250), new Vector2(180, 60));
            Btn("BtnSync", root, "同步", new Color(0.20f, 0.45f, 0.75f, 1f), new Vector2(280, -250), new Vector2(140, 60));

            PrefabUtility.SaveAsPrefabAsset(root.gameObject, OutDir(spec) + "/Room.prefab");
            Object.DestroyImmediate(root.gameObject);
            Debug.Log("[CardGamePrefabBuilder] " + spec.Key + " Room.prefab created");
        }
    }
}
