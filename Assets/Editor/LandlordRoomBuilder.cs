// 斗地主牌桌生成器（V2 美术版 · 文字独立为 Text）
//
// 设计稿：C:\Users\71081\Desktop\vendor美术\blandlord\ddz_room\斗地主房间_可编辑.psd（1672x941）
// 图片：Assets/NiuMa/Game/Landlord/Room/
//   背景 scene_bg.png 是「房间背景+座椅+牌桌」重新合成的干净图（PSD 里的合并层带 UI，弃用）
//
// 布局：设计稿是 16:9（1672x941），真机是 20:9，垂直空间更小。
// 所以不用设计稿的绝对坐标，改成：
//   顶部行贴「安全顶线 +250」、底部行贴「安全底线 -250」、
//   左右玩家贴两侧、手牌居中偏下、出牌按钮竖排在右侧。
//   这样 16:9 / 20:9 都不会被相机裁掉。
//
// 节点名必须与 Game/Landlord/Room.lua 一致：
//   Info / Table / Hand / CardTemplate / Player0..2 / BtnPlay / BtnPass / BtnSync
//
// 用法：
//   Unity.exe -quit -batchmode -projectPath <client> \
//     -executeMethod NiuMa.EditorTools.LandlordRoomBuilder.Build -logFile -
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace NiuMa.EditorTools
{
    public static class LandlordRoomBuilder
    {
        private const string ART = "Assets/NiuMa/Game/Landlord/Room/";
        private const string FONT = "Assets/NiuMa/Font/W120.ttf";
        private const string PREFAB = "Assets/NiuMa/Resources/Prefabs/Game/Landlord/Room.prefab";
        private const string CARD_BACK = "Assets/NiuMa/Game/CardShared/Cards/frp.png";
        private const string WHITE = "Assets/NiuMa/Game/Common/ui_white.png";

        // 安全区（以画布中心为基准，真机实测 20:9 时 ±300 内可见）
        private const float SAFE_TOP = 250f;
        private const float SAFE_BOTTOM = -250f;

        private static Font _font;

        [MenuItem("NiuMa/Build Landlord Room (美术牌桌 V2)")]
        public static void Build()
        {
            _font = AssetDatabase.LoadAssetAtPath<Font>(FONT);

            var root = new GameObject("Room", typeof(RectTransform));
            var rt = root.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            root.AddComponent<NiuMa.LuaMessageBehaviour>()._luaScript = "Game.Landlord.Room";

            var design = new GameObject("Design", typeof(RectTransform));
            design.transform.SetParent(root.transform, false);
            Stretch(design.GetComponent<RectTransform>());

            // 背景铺满
            Stretch(MakeImage("Bg", design.transform, Load("scene_bg"), Color.white).GetComponent<RectTransform>());

            // ===== 顶部：返回 / 模式 / 设置 / 网络 =====
            var back = MakeButton("BtnBack", root.transform, Load("top_back_frame"), 93f, 94f, AnchorTopLeft);
            AddChildImage("Arrow", back.transform, Load("top_back_arrow"), 23f, 25f, 45f, 44f);

            var mode = MakeImage("TopMode", design.transform, Load("top_mode_frame"), Color.white);
            PlaceCentered(mode, 0f, SAFE_TOP, 350f, 61f, 0.5f, 1f);
            var modeText = MakeText("Text", mode.transform, "经典模式", 28, Color.white);
            Stretch(modeText.GetComponent<RectTransform>());

            var setting = MakeButton("BtnSetting", design.transform, Load("top_setting_frame"), 72f, 71f, AnchorTopRight);
            AddChildImage("Gear", setting.transform, Load("top_setting_gear"), 13f, 13f, 42f, 42f);

            var net = MakeImage("TopNet", design.transform, null, Color.clear);
            PlaceCentered(net, -120f, SAFE_TOP + 5f, 110f, 30f, 1f, 1f);
            var wifi = MakeImage("Wifi", net.transform, Load("top_net_wifi"), Color.white);
            PlaceRelLeft(wifi, 0f, 0f, 39f, 30f);
            var ping = MakeText("Ping", net.transform, "16ms", 24, new Color(0.6f, 1f, 0.7f, 1f));
            PlaceRelLeft(ping, 47f, 7f, 63f, 24f);

            // ===== 两侧玩家（对手）=====
            MakeOpponent("Player1", root.transform, left: true);
            MakeOpponent("Player2", root.transform, left: false);

            // ===== 自己（底部左）=====
            var self = new GameObject("Player0", typeof(RectTransform));
            self.transform.SetParent(root.transform, false);
            var selfRt = self.GetComponent<RectTransform>();
            selfRt.anchorMin = selfRt.anchorMax = new Vector2(0.5f, 0.5f);
            selfRt.pivot = new Vector2(0f, 0f);
            selfRt.sizeDelta = new Vector2(294f, 152f);
            selfRt.anchoredPosition = new Vector2(-760f, SAFE_BOTTOM);
            AddChildImage("Avatar", self.transform, Load("player_self_avatar"), 0f, 0f, 153f, 152f);
            AddChildText("Nick", self.transform, "玩家", 29, 166f, 45f, 128f, 30f);
            AddChildImage("CoinIcon", self.transform, Load("player_self_coin_icon"), 163f, 89f, 42f, 42f);
            AddChildText("Coin", self.transform, "0", 29, 214f, 96f, 80f, 30f);

            // ===== 底部按钮：聊天 / 表情 / 托管 / 准备 =====
            // 说明：设计稿底部的「聊天/表情/托管」会被手牌盖住且当前无功能，
            // 这里先不创建；等要做聊天/表情/托管功能时再加回来（美术图已切好）。
            var ready = MakeButton("BtnReady", root.transform, Load("btn_ready_frame"), 244f, 97f, AnchorBottomRight);
            var readyText = MakeText("Text", ready.transform, "准备", 45, Color.white);
            Stretch(readyText.GetComponent<RectTransform>());
            readyText.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;

            // ===== 手牌区 =====
            var hand = new GameObject("Hand", typeof(RectTransform));
            hand.transform.SetParent(root.transform, false);
            var handRt = hand.GetComponent<RectTransform>();
            handRt.anchorMin = handRt.anchorMax = new Vector2(0.5f, 0.5f);
            handRt.pivot = new Vector2(0.5f, 0f);
            handRt.sizeDelta = new Vector2(1120f, 140f);
            handRt.anchoredPosition = new Vector2(0f, -150f);
            hand.AddComponent<HorizontalLayoutGroup>().enabled = false;

            var tpl = MakeImage("CardTemplate", hand.transform, A(CARD_BACK), Color.white);
            var tplRt = tpl.GetComponent<RectTransform>();
            tplRt.anchorMin = tplRt.anchorMax = new Vector2(0.5f, 0.5f);
            tplRt.pivot = new Vector2(0.5f, 0f);
            tplRt.sizeDelta = new Vector2(96f, 132f);
            var face = MakeImage("Face", tpl.transform, null, Color.white);
            Stretch(face.GetComponent<RectTransform>());
            var cardText = MakeText("Text", tpl.transform, "", 26, Color.black);
            Stretch(cardText.GetComponent<RectTransform>());
            tpl.SetActive(false);

            // ===== 信息条（房间号/轮次提示）=====
            var info = MakeText("Info", root.transform, "", 30, Color.white);
            PlaceCentered(info, 0f, SAFE_TOP - 120f, 900f, 44f, 0.5f, 1f);

            // ===== 操作按钮：同步 / 不出 / 出牌（右侧竖排）=====
            MakeOpButton("BtnSync", root.transform, "btn_trustee", "同步", 120f, 130f, 64f, 30);
            MakeOpButton("BtnPass", root.transform, "btn_trustee", "不出", 260f, 130f, 64f, 30);
            MakeOpButton("BtnPlay", root.transform, "btn_ready", "出牌", 400f, 130f, 64f, 32);

            // 兼容节点
            var table = new GameObject("Table", typeof(RectTransform));
            table.transform.SetParent(root.transform, false);
            var tableRt = table.GetComponent<RectTransform>();
            tableRt.anchorMin = tableRt.anchorMax = new Vector2(0.5f, 0.5f);
            tableRt.sizeDelta = new Vector2(1200f, 300f);
            tableRt.anchoredPosition = new Vector2(0f, 120f);

            Directory.CreateDirectory(Path.GetDirectoryName(PREFAB));
            PrefabUtility.SaveAsPrefabAsset(root, PREFAB);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[LLRoom] Landlord Room V2 生成完成 -> " + PREFAB);
        }

        // ================= 组件拼装 =================

        private static void MakeOpponent(string name, Transform parent, bool left)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(left ? 0f : 1f, 0.5f);
            rt.sizeDelta = new Vector2(250f, 126f);
            rt.anchoredPosition = new Vector2(left ? -770f : 770f, 40f);

            string p = left ? "player_left" : "player_right";
            AddChildImage("InfoBox", go.transform, Load(p + "_infobox"), left ? 0f : 1f, 25f, 250f, 101f);
            AddChildImage("Avatar", go.transform, Load(p + "_avatar"), 14f, 28f, 97f, 97f);
            AddChildImage("Crown", go.transform, Load(p + "_crown"), left ? 46f : 35f, 0f, 30f, 23f);
            AddChildText("Nick", go.transform, "玩家", 22, 127f, 45f, 90f, 26f);
            AddChildImage("CoinIcon", go.transform, Load(p + "_coin_icon"), 119f, 79f, 31f, 32f);
            AddChildText("Coin", go.transform, "0", 22, 156f, 85f, 70f, 26f);
        }

        private static void MakeBottomButton(string name, Transform parent, string artPrefix, string label,
            float x, float w, float h, int size)
        {
            var go = MakeImage(name, parent, Load(artPrefix + "_frame"), Color.white);
            go.GetComponent<Image>().raycastTarget = true;
            go.AddComponent<Button>();
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x, SAFE_BOTTOM);

            AddChildImage("Icon", go.transform, Load(artPrefix + "_icon"), 27f, 18f, 42f, 42f);
            var txt = MakeText("Text", go.transform, label, size, Color.white);
            PlaceRelLeft(txt, 78f, 25f, w - 90f, h - 30f);
        }

        /// <summary>底部操作按钮（同步/不出/出牌）：纯底框 + 居中文字，无图标</summary>
        private static void MakeOpButton(string name, Transform parent, string artPrefix, string label,
            float x, float w, float h, int size)
        {
            var go = MakeButton(name, parent, Load(artPrefix + "_frame"), w, h, AnchorBottomCenter, x);
            var txt = MakeText("Text", go.transform, label, size, Color.white);
            var rt = txt.GetComponent<RectTransform>();
            Stretch(rt);
            txt.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;
        }
        // ================= 摆放 =================

        private const int AnchorTopLeft = 0;
        private const int AnchorTopRight = 1;
        private const int AnchorMiddleRight = 2;
        private const int AnchorBottomRight = 3;
        private const int AnchorBottomCenter = 4;

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static GameObject MakeButton(string name, Transform parent, Sprite sprite, float w, float h, int anchor, float extraX = 0f)
        {
            var go = MakeImage(name, parent, sprite, Color.white);
            go.GetComponent<Image>().raycastTarget = true;
            go.AddComponent<Button>();
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(w, h);
            switch (anchor)
            {
                case AnchorTopLeft:
                    rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0f, 1f);
                    rt.anchoredPosition = new Vector2(-790f, SAFE_TOP + 30f);
                    break;
                case AnchorTopRight:
                    rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(1f, 1f);
                    rt.anchoredPosition = new Vector2(790f, SAFE_TOP + 30f);
                    break;
                case AnchorBottomRight:
                    rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(1f, 0f);
                    rt.anchoredPosition = new Vector2(790f, SAFE_BOTTOM);
                    break;
                case AnchorMiddleRight:
                    rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(1f, 0.5f);
                    rt.anchoredPosition = new Vector2(600f, extraX);
                    break;
                case AnchorBottomCenter:
                    rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0f);
                    rt.anchoredPosition = new Vector2(extraX, SAFE_BOTTOM);
                    break;
            }
            return go;
        }

        private static void PlaceCentered(GameObject go, float x, float y, float w, float h, float pivotX, float pivotY)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(pivotX, pivotY);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x, y);
        }

        private static void PlaceRelLeft(GameObject go, float x, float y, float w, float h)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x, -y);
        }

        private static void AddChildImage(string name, Transform parent, Sprite sprite, float x, float y, float w, float h)
        {
            var go = MakeImage(name, parent, sprite, Color.white);
            PlaceRelLeft(go, x, y, w, h);
        }

        private static void AddChildText(string name, Transform parent, string text, int size, float x, float y, float w, float h)
        {
            var go = MakeText(name, parent, text, size, Color.white);
            PlaceRelLeft(go, x, y, w, h);
        }

        // ================= 基础件 =================

        private static Sprite A(string path)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp == null) Debug.LogWarning("[LLRoom] 素材缺失: " + path);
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
            t.alignment = TextAnchor.MiddleLeft;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return go;
        }
    }
}
