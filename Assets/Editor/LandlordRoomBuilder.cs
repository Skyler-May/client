// 斗地主牌桌生成器 · V3（准备阶段，严格按新 PSD 布局）
//
// 设计稿：C:\Users\71081\Desktop\vendor美术\blandlord\ddz_room\斗地主房间_可编辑.psd（1672x941）
// 切图：Assets/NiuMa/Game/Landlord/Room/（背景已把「背景+牌桌」合成一张 scene_bg）
//
// PSD 里只有「准备阶段」的 UI：返回 / 模式条 / 托管 / 设置 / 左右玩家 / 自己 / 准备 / 聊天 / 表情。
// 出牌、手牌、同步等运行时 UI 还没有设计稿，这里按可用性先放在底部，
// 位置集中在本文件的「运行时 UI」区域，等新素材到了只改那几行。
//
// 布局：设计稿 1672x941，真机 20:9（竖直可视约 ±300），所以：
//   顶部元素贴 +250、底部元素贴 -250、左右玩家贴两侧、准备按钮放牌桌中央。
//
// 节点名必须与 Game/Landlord/Room.lua 一致（Lua 从根节点 Find）：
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

        private const float TOP_LINE = 250f;
        private const float BOTTOM_LINE = -250f;

        private static Font _font;

        [MenuItem("NiuMa/Build Landlord Room (美术牌桌 V3)")]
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

            var bg = MakeImage("Bg", root.transform, Load("scene_bg"), Color.white);
            bg.GetComponent<Image>().raycastTarget = true;   // 挡住穿透
            Stretch(bg.GetComponent<RectTransform>());

            // ===== 顶部 =====
            var back = ArtButton("BtnBack", root.transform, "top_back", 60f, 60f, Pivot.TopLeft);
            AddChild("Arrow", back.transform, Load("top_back_arrow"), 10f, 10f, 40f, 40f);

            var mode = MakeImage("TopMode", root.transform, Load("top_mode_frame"), Color.white);
            Center(mode, 0f, TOP_LINE, 347f, 38f, 0.5f, 1f);
            var modeText = MakeText("Text", mode.transform, "经典模式-初级场-底分1", 24, Color.white);
            Stretch(modeText.GetComponent<RectTransform>());
            modeText.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;

            var trustee = ArtButton("BtnTrustee", root.transform, "top_trustee", 79f, 40f, Pivot.TopRight, 117f);
            AddChild("Icon", trustee.transform, Load("top_trustee_icon"), 15f, 10f, 22f, 22f);
            AddText("Text", trustee.transform, "托管", 17, 40f, 10f, 34f, 20f);

            var setting = ArtButton("BtnSetting", root.transform, "top_setting", 60f, 60f, Pivot.TopRight);
            AddChild("Gear", setting.transform, Load("top_setting_gear"), 9f, 9f, 40f, 40f);

            // ===== 左右玩家 =====
            MakeOpponent("Player1", root.transform, true);
            MakeOpponent("Player2", root.transform, false);

            // ===== 自己（左下）=====
            var self = new GameObject("Player0", typeof(RectTransform));
            self.transform.SetParent(root.transform, false);
            var srt = self.GetComponent<RectTransform>();
            srt.anchorMin = srt.anchorMax = new Vector2(0.5f, 0.5f);
            srt.pivot = new Vector2(0f, 0f);
            srt.sizeDelta = new Vector2(160f, 60f);
            srt.anchoredPosition = new Vector2(-766f, BOTTOM_LINE);
            AddChild("Avatar", self.transform, Load("player_self_avatar"), 0f, 0f, 60f, 60f);
            AddText("Nick", self.transform, "玩家", 18, 61f, 15f, 80f, 18f);
            AddChild("CoinIcon", self.transform, Load("player_self_coin_icon"), 58f, 32f, 22f, 22f);
            AddText("Coin", self.transform, "0", 18, 80f, 34f, 60f, 18f);

            // ===== 底部右侧：表情 / 聊天 =====
            var emoji = ArtButton("BtnEmoji", root.transform, "btn_emoji", 80f, 39f, Pivot.BottomRight, 124f);
            AddChild("Icon", emoji.transform, Load("btn_emoji_icon"), 11f, 8f, 24f, 24f);
            AddText("Text", emoji.transform, "表情", 17, 40f, 11f, 32f, 18f);

            var chat = ArtButton("BtnChat", root.transform, "btn_chat", 80f, 40f, Pivot.BottomRight);
            AddChild("Icon", chat.transform, Load("btn_chat_icon"), 11f, 9f, 22f, 22f);
            AddText("Text", chat.transform, "聊天", 17, 40f, 11f, 32f, 18f);

            // ===== 准备（牌桌中央）=====
            var ready = MakeImage("BtnReady", root.transform, Load("btn_ready_frame"), Color.white);
            ready.GetComponent<Image>().raycastTarget = true;
            ready.AddComponent<Button>();
            Center(ready, 0f, 40f, 123f, 48f, 0.5f, 0.5f);   // 设计稿在桌面中央，但手牌会盖住，暂时上移
            var readyText = MakeText("Text", ready.transform, "准备", 26, Color.white);
            Stretch(readyText.GetComponent<RectTransform>());
            readyText.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;

            // ================= 运行时 UI（PSD 暂无，位置集中在这里）=================
            var hand = new GameObject("Hand", typeof(RectTransform));
            hand.transform.SetParent(root.transform, false);
            var hrt = hand.GetComponent<RectTransform>();
            hrt.anchorMin = hrt.anchorMax = new Vector2(0.5f, 0.5f);
            hrt.pivot = new Vector2(0.5f, 0f);
            hrt.sizeDelta = new Vector2(1120f, 140f);
            hrt.anchoredPosition = new Vector2(0f, -150f);

            var tpl = MakeImage("CardTemplate", hand.transform, A(CARD_BACK), Color.white);
            var trt = tpl.GetComponent<RectTransform>();
            trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0.5f);
            trt.pivot = new Vector2(0.5f, 0f);
            trt.sizeDelta = new Vector2(96f, 132f);
            var face = MakeImage("Face", tpl.transform, null, Color.white);
            Stretch(face.GetComponent<RectTransform>());
            var cardText = MakeText("Text", tpl.transform, "", 22, Color.black);
            Stretch(cardText.GetComponent<RectTransform>());
            tpl.SetActive(false);

            var info = MakeText("Info", root.transform, "", 22, Color.white);
            Center(info, 0f, TOP_LINE - 50f, 900f, 32f, 0.5f, 1f);
            info.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;

            // 斗地主没有「同步」这个概念，已移除；只有 出牌 / 不出
            MakeOpButton("BtnPass", root.transform, "不出", 210f, 130f, 56f, 22);
            MakeOpButton("BtnPlay", root.transform, "出牌", 60f, 130f, 56f, 22);

            var table = new GameObject("Table", typeof(RectTransform));
            table.transform.SetParent(root.transform, false);
            var tabRt = table.GetComponent<RectTransform>();
            tabRt.anchorMin = tabRt.anchorMax = new Vector2(0.5f, 0.5f);
            tabRt.sizeDelta = new Vector2(1200f, 300f);
            tabRt.anchoredPosition = new Vector2(0f, 60f);

            Directory.CreateDirectory(Path.GetDirectoryName(PREFAB));
            PrefabUtility.SaveAsPrefabAsset(root, PREFAB);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[LLRoom] Landlord Room V3 生成完成 -> " + PREFAB);
        }

        // ================= 组件 =================

        private static void MakeOpponent(string name, Transform parent, bool left)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(left ? 0f : 1f, 0.5f);
            rt.sizeDelta = new Vector2(146f, 82f);
            rt.anchoredPosition = new Vector2(left ? -766f : 768f, 74f);

            string p = left ? "player_left" : "player_right";
            AddChild("InfoBox", go.transform, Load(p + "_infobox"), left ? 0f : 2f, 21f, 146f, 61f);
            AddChild("Avatar", go.transform, Load(p + "_avatar"), 0f, 22f, 60f, 60f);
            AddChild("Crown", go.transform, Load(p + "_crown"), 15f, 0f, 30f, 23f);
            AddText("Nick", go.transform, "玩家", 18, 62f, 30f, 80f, 18f);
            AddChild("CoinIcon", go.transform, Load(p + "_coin_icon"), 56f, 48f, 24f, 24f);
            AddText("Coin", go.transform, "0", 18, 80f, 52f, 60f, 18f);
        }

        private static void MakeOpButton(string name, Transform parent, string label, float x, float w, float h, int size)
        {
            var go = MakeImage(name, parent, A(WHITE), new Color(0.05f, 0.15f, 0.35f, 0.72f));
            go.GetComponent<Image>().raycastTarget = true;
            go.AddComponent<Button>();
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x, -200f);
            var t = MakeText("Text", go.transform, label, size, Color.white);
            Stretch(t.GetComponent<RectTransform>());
            t.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;
        }

        // ================= 摆放 =================

        private enum Pivot { TopLeft, TopRight, BottomRight }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void Center(GameObject go, float x, float y, float w, float h, float px, float py)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(px, py);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x, y);
        }

        private static GameObject ArtButton(string name, Transform parent, string prefix, float w, float h,
            Pivot pivot, float rightMargin = 34f)
        {
            var go = MakeImage(name, parent, Load(prefix + "_frame"), Color.white);
            go.GetComponent<Image>().raycastTarget = true;
            go.AddComponent<Button>();
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            switch (pivot)
            {
                case Pivot.TopLeft:
                    rt.pivot = new Vector2(0f, 1f);
                    rt.anchoredPosition = new Vector2(-800f + 34f, TOP_LINE);
                    break;
                case Pivot.TopRight:
                    rt.pivot = new Vector2(1f, 1f);
                    rt.anchoredPosition = new Vector2(800f - rightMargin, TOP_LINE);
                    break;
                case Pivot.BottomRight:
                    rt.pivot = new Vector2(1f, 0f);
                    rt.anchoredPosition = new Vector2(800f - rightMargin, BOTTOM_LINE);
                    break;
            }
            return go;
        }

        private static void AddChild(string name, Transform parent, Sprite sprite, float x, float y, float w, float h)
        {
            var go = MakeImage(name, parent, sprite, Color.white);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x, -y);
        }

        private static void AddText(string name, Transform parent, string text, int size, float x, float y, float w, float h)
        {
            var go = MakeText(name, parent, text, size, Color.white);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x, -y);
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
