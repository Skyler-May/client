// 「仿原厂外观」牌桌生成器：用厂商素材重建 4 款搬运游戏的 Room 预制体。
//
// 布局（1280x720）：
//   Bg(原厂牌桌背景, 按游戏着色) + 座位(Player0..N) + 中央信息区(Info)
//   + 底部手牌区(Hand/CardTemplate) + 右下操作按钮(BtnPlay/BtnPass/BtnSync)
//
// 节点名必须与 Game/<game>/Room.lua.txt 一致：
//   Info、Hand、CardTemplate、BtnPlay、BtnPass、BtnSync、Player0..N
//
// 牌面图片由 Lua 在运行期按牌 id 从 cardshared.ab 加载（见 CardArtSetup）。
//
// 用法：
//   Unity.exe -quit -batchmode -projectPath <client> \
//     -executeMethod NiuMa.EditorTools.CardRoomBuilder.BuildAll -logFile -
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace NiuMa.EditorTools
{
    public static class CardRoomBuilder
    {
        private const string FontPath = "Assets/NiuMa/Font/W120.ttf";
        private const string GuanBg = "Assets/NiuMa/Game/GuanDan/Room/Background/bg.png";
        private const string CardBack = "Assets/NiuMa/Game/CardShared/Cards/frp.png";
        private const string SeatBg = "Assets/NiuMa/Common/room_item_bg.png";
        private const string BtnBg = "Assets/NiuMa/Game/GuanDan/Common/button_bg.png";
        private const string BtnBgRed = "Assets/NiuMa/Game/GuanDan/Common/button_bg_red.png";
        private const string White = "Assets/NiuMa/Game/Common/ui_white.png";

        private const float W = 1280f;
        private const float H = 720f;
        private const float CardW = 96f;
        private const float CardH = 132f;

        private class RoomCfg
        {
            public string Game;
            public int Seats;
            public Color Tint;        // 背景色调（麻将偏绿、牛牛偏紫）
            public string Bundle;
            public bool ShowPlay;     // 是否需要「出牌/不出」按钮
        }

        private static readonly RoomCfg[] Configs =
        {
            new RoomCfg { Game = "Landlord",        Seats = 3, Tint = Color.white,                    Bundle = "prefabs/landlord.ab",        ShowPlay = true  },
            new RoomCfg { Game = "PaoDeKuai",       Seats = 3, Tint = Color.white,                    Bundle = "prefabs/paodekuai.ab",       ShowPlay = true  },
            new RoomCfg { Game = "NiuNiu",          Seats = 5, Tint = new Color(0.92f, 0.85f, 1f),     Bundle = "prefabs/niuniu.ab",          ShowPlay = false },
            new RoomCfg { Game = "ZhejiangMahjong", Seats = 4, Tint = new Color(0.80f, 1.00f, 0.86f),  Bundle = "prefabs/zhejiangmahjong.ab", ShowPlay = true  },
        };

        [MenuItem("NiuMa/Build Card Game Rooms (仿原厂)")]
        public static void BuildAll()
        {
            var sb = new StringBuilder();
            Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            Texture bg = AssetDatabase.LoadAssetAtPath<Texture2D>(GuanBg);
            Sprite cardBack = AssetDatabase.LoadAssetAtPath<Sprite>(CardBack);
            Sprite seatBg = AssetDatabase.LoadAssetAtPath<Sprite>(SeatBg);
            Sprite btn = AssetDatabase.LoadAssetAtPath<Sprite>(BtnBg);
            Sprite btnRed = AssetDatabase.LoadAssetAtPath<Sprite>(BtnBgRed);
            Sprite white = AssetDatabase.LoadAssetAtPath<Sprite>(White);

            if (bg == null) Debug.LogWarning("[RoomBuilder] 缺少牌桌背景 " + GuanBg);
            if (cardBack == null) Debug.LogWarning("[RoomBuilder] 缺少牌背 " + CardBack);

            foreach (var cfg in Configs)
            {
                var root = new GameObject("Room", typeof(RectTransform));
                // 【关键】牌桌必须挂 LuaMessageBehaviour（LuaBehaviour 的子类）：
                // 它才会读取 Lua 模块里的 messages 列表并注册消息处理器；
                // 只挂基类 LuaBehaviour 的话，Start 能跑但所有 Msg* 都会
                // 报 "has no handler"，手牌/出牌全部无响应。
                var lua = root.AddComponent<NiuMa.LuaMessageBehaviour>();
                lua._luaScript = "Game." + cfg.Game + ".Room";
                // 跟随父容器自适应
                var rt = root.GetComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;

                // 背景
                var bgGo = new GameObject("Bg", typeof(RectTransform));
                bgGo.transform.SetParent(root.transform, false);
                var raw = bgGo.AddComponent<RawImage>();
                raw.texture = bg;
                raw.color = cfg.Tint;
                raw.raycastTarget = false;
                Stretch(bgGo.GetComponent<RectTransform>());

                // 中央信息
                var info = MakeText("Info", root.transform, font, "", 30, Color.white);
                var infoRt = info.GetComponent<RectTransform>();
                infoRt.anchorMin = new Vector2(0f, 1f);
                infoRt.anchorMax = new Vector2(1f, 1f);
                infoRt.pivot = new Vector2(0.5f, 1f);
                infoRt.sizeDelta = new Vector2(-80f, 52f);
                infoRt.anchoredPosition = new Vector2(0f, -12f);
                var infoTxt = info.GetComponent<Text>();
                infoTxt.color = new Color(1f, 0.95f, 0.6f, 1f);

                // 座位
                for (int i = 0; i < cfg.Seats; i++)
                {
                    AddSeat(root.transform, "Player" + i, i, cfg.Seats, font, seatBg);
                }

                // 手牌区
                var hand = new GameObject("Hand", typeof(RectTransform));
                hand.transform.SetParent(root.transform, false);
                var handRt = hand.GetComponent<RectTransform>();
                handRt.anchorMin = new Vector2(0.5f, 0f);
                handRt.anchorMax = new Vector2(0.5f, 0f);
                handRt.pivot = new Vector2(0.5f, 0f);
                handRt.sizeDelta = new Vector2(W - 120f, CardH + 16f);
                handRt.anchoredPosition = new Vector2(0f, 260f);
                var hlg = hand.AddComponent<HorizontalLayoutGroup>();
                hlg.childAlignment = TextAnchor.MiddleCenter;
                hlg.spacing = -18f;                 // 叠牌效果
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = false;
                hlg.childControlWidth = false;
                hlg.childControlHeight = false;

                // 牌模板（Lua 会改 sprite 换成真实牌面）
                var tpl = new GameObject("CardTemplate", typeof(RectTransform));
                tpl.transform.SetParent(hand.transform, false);
                var tplRt = tpl.GetComponent<RectTransform>();
                tplRt.sizeDelta = new Vector2(CardW, CardH);

                // 牌模板分两层（顺序很重要）：
                //   Bg   —— 白色牌背，先绘制（麻将牌面是透明底字形，必须垫底色）
                //   Face —— 牌面图，后绘制并盖在 Bg 上
                // 注意：不能把 Bg 放在「有 Image 的父节点」下面，那种写法 Bg 会盖住牌面。
                var tplBg = new GameObject("Bg", typeof(RectTransform));
                tplBg.transform.SetParent(tpl.transform, false);
                var tplBgRt = tplBg.GetComponent<RectTransform>();
                tplBgRt.anchorMin = Vector2.zero;
                tplBgRt.anchorMax = Vector2.one;
                tplBgRt.offsetMin = Vector2.zero;
                tplBgRt.offsetMax = Vector2.zero;
                var tplBgImg = tplBg.AddComponent<Image>();
                var whiteSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/NiuMa/Game/Common/ui_white.png");
                if (whiteSp != null) tplBgImg.sprite = whiteSp;
                tplBgImg.color = new Color(1f, 1f, 1f, 0.96f);
                tplBgImg.raycastTarget = false;

                var tplFace = new GameObject("Face", typeof(RectTransform));
                tplFace.transform.SetParent(tpl.transform, false);
                var tplFaceRt = tplFace.GetComponent<RectTransform>();
                tplFaceRt.anchorMin = Vector2.zero;
                tplFaceRt.anchorMax = Vector2.one;
                tplFaceRt.offsetMin = Vector2.zero;
                tplFaceRt.offsetMax = Vector2.zero;
                var tplImg = tplFace.AddComponent<Image>();
                tplImg.sprite = cardBack;
                tplImg.preserveAspect = true;
                tplImg.raycastTarget = false;
                var lbl = MakeText("Text", tpl.transform, font, "", 26, Color.black);
                Stretch(lbl.GetComponent<RectTransform>());
                tpl.SetActive(false);

                // 操作按钮
                float bx = -60f;
                MakeButton("BtnSync", root.transform, btn, font, "同步", bx, 150f, new Vector2(150f, 62f));
                if (cfg.ShowPlay)
                {
                    MakeButton("BtnPass", root.transform, btn, font, "不出", bx - 170f, 150f, new Vector2(150f, 62f));
                    MakeButton("BtnPlay", root.transform, btnRed, font, "出牌", bx - 340f, 150f, new Vector2(150f, 62f));
                }

                Save(root, "Assets/NiuMa/Resources/Prefabs/Game/" + cfg.Game + "/Room.prefab");
                sb.AppendLine("[RoomBuilder] " + cfg.Game + " ok (seats=" + cfg.Seats + ")");
            }

            Debug.Log(sb.ToString());
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void AddSeat(Transform parent, string name, int index, int total, Font font, Sprite seatBg)
        {
            // 座位沿牌桌边缘分布：0 号在下方中间，其余顺时针
            Vector2 pos;
            switch (total)
            {
                case 3:
                    pos = index == 0 ? new Vector2(0f, -170f)
                        : index == 1 ? new Vector2(-450f, 170f)
                        : new Vector2(450f, 170f);
                    break;
                case 4:
                    pos = index == 0 ? new Vector2(0f, -170f)
                        : index == 1 ? new Vector2(-470f, 60f)
                        : index == 2 ? new Vector2(0f, 235f)
                        : new Vector2(470f, 60f);
                    break;
                default: // 5 座
                    pos = index == 0 ? new Vector2(0f, -170f)
                        : index == 1 ? new Vector2(-470f, 120f)
                        : index == 2 ? new Vector2(-260f, 250f)
                        : index == 3 ? new Vector2(260f, 250f)
                        : new Vector2(470f, 120f);
                    break;
            }

            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(210f, 64f);
            rt.anchoredPosition = pos;

            var img = go.AddComponent<Image>();
            img.sprite = seatBg;
            img.type = Image.Type.Sliced;
            img.color = new Color(0f, 0f, 0f, 0.55f);
            img.raycastTarget = false;

            var txt = MakeText("Name", go.transform, font, "座位" + index, 28, Color.white);
            Stretch(txt.GetComponent<RectTransform>());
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

        private static void MakeButton(string name, Transform parent, Sprite bg, Font font,
            string label, float x, float y, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(1f, 0f);
            rt.sizeDelta = size;
            rt.anchoredPosition = new Vector2(x, y);
            var img = go.AddComponent<Image>();
            img.sprite = bg;
            img.type = Image.Type.Sliced;
            img.raycastTarget = true;
            go.AddComponent<Button>();
            var t = MakeText("Text", go.transform, font, label, 30, Color.white);
            Stretch(t.GetComponent<RectTransform>());
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void Save(GameObject go, string path)
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
        }
    }
}
