// 斗地主「加入房间」弹窗生成器
//
// 为什么单独做一个预制体：
//   Hall.prefab 由美术/策划在 Unity 里手工调整过布局，直接往里加节点会覆盖他们的改动，
//   所以这里产出独立的 DlgJoin.prefab，运行时加载后交给厂商通用模块 Hall.DlgJoinRoom 驱动。
//
// 节点结构必须与 Hall/DlgJoinRoom.lua 的约定一致（生产游戏都是这套）：
//   Frame/BtnClose
//   Frame/num1..num6/Text      ← 6 个数字格
//   Frame/Btn0..Btn9           ← 数字键盘
//   Frame/BtnDelete            ← 删除
//   Frame/BtnReinput           ← 重输
//
// 用法：
//   Unity.exe -quit -batchmode -projectPath <client> \
//     -executeMethod NiuMa.EditorTools.LandlordJoinDialogBuilder.Build -logFile -
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace NiuMa.EditorTools
{
    public static class LandlordJoinDialogBuilder
    {
        private const string FONT = "Assets/NiuMa/Font/W120.ttf";
        private const string DIALOG_BG = "Assets/NiuMa/Game/Guandan/Common/dialog_bg.png";
        private const string WHITE = "Assets/NiuMa/Game/Common/ui_white.png";
        private const string PREFAB = "Assets/NiuMa/Resources/Prefabs/Game/Landlord/DlgJoin.prefab";

        private static Font _font;

        [MenuItem("NiuMa/Build Landlord Join Dialog (加入弹窗)")]
        public static void Build()
        {
            _font = AssetDatabase.LoadAssetAtPath<Font>(FONT);
            Sprite bg = AssetDatabase.LoadAssetAtPath<Sprite>(DIALOG_BG);
            Sprite white = AssetDatabase.LoadAssetAtPath<Sprite>(WHITE);
            if (bg == null) Debug.LogWarning("[LLJoin] 缺少 dialog_bg: " + DIALOG_BG);
            if (white == null) Debug.LogWarning("[LLJoin] 缺少 ui_white: " + WHITE);

            var root = new GameObject("DlgJoin", typeof(RectTransform));
            var rrt = root.GetComponent<RectTransform>();
            rrt.anchorMin = Vector2.zero;
            rrt.anchorMax = Vector2.one;
            rrt.offsetMin = Vector2.zero;
            rrt.offsetMax = Vector2.zero;

            // ---- 遮罩（挡住穿透）----
            var mask = NewImage("Mask", root.transform, null, new Color(0f, 0f, 0f, 0.55f));
            Stretch(mask);

            // ---- 面板：节点名必须是 Frame ----
            var frame = NewImage("Frame", root.transform, bg, new Color(1f, 1f, 1f, 0.98f));
            var frt = frame.GetComponent<RectTransform>();
            frt.anchorMin = frt.anchorMax = new Vector2(0.5f, 0.5f);
            frt.pivot = new Vector2(0.5f, 0.5f);
            frt.sizeDelta = new Vector2(600f, 600f);
            frt.anchoredPosition = Vector2.zero;

            var title = NewText("Title", frame.transform, "输入 6 位房号", 34, Color.white);
            var trt = title.GetComponent<RectTransform>();
            trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 1f);
            trt.pivot = new Vector2(0.5f, 1f);
            trt.sizeDelta = new Vector2(520f, 48f);
            trt.anchoredPosition = new Vector2(0f, -12f);

            // ---- 6 个数字格：num1..num6/Text ----
            for (int i = 1; i <= 6; i++)
            {
                var box = NewImage("num" + i, frame.transform, white, new Color(0.12f, 0.24f, 0.42f, 1f));
                var brt = box.GetComponent<RectTransform>();
                brt.anchorMin = brt.anchorMax = new Vector2(0.5f, 1f);
                brt.pivot = new Vector2(0.5f, 1f);
                brt.sizeDelta = new Vector2(70f, 72f);
                brt.anchoredPosition = new Vector2((i - 3.5f) * 80f, -68f);

                var txt = NewText("Text", box.transform, "", 38, Color.white);
                Stretch(txt);
            }

            // ---- 键盘：Btn0..Btn9 / BtnDelete / BtnReinput ----
            // 布局：4 行 x 3 列，最后一行是 删除 / 0 / 重输
            string[,] keys =
            {
                { "1", "2", "3" },
                { "4", "5", "6" },
                { "7", "8", "9" },
                { "BtnDelete", "0", "BtnReinput" }
            };
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    string key = keys[row, col];
                    bool isSpecial = key == "BtnDelete" || key == "BtnReinput";
                    string nodeName = isSpecial ? key : "Btn" + key;
                    Color c = isSpecial ? new Color(0.45f, 0.2f, 0.2f, 1f) : new Color(0.16f, 0.34f, 0.58f, 1f);

                    var btn = NewImage(nodeName, frame.transform, white, c);
                    btn.GetComponent<Image>().raycastTarget = true;
                    btn.AddComponent<Button>();
                    var brt = btn.GetComponent<RectTransform>();
                    brt.anchorMin = brt.anchorMax = new Vector2(0.5f, 1f);
                    brt.pivot = new Vector2(0.5f, 1f);
                    brt.sizeDelta = new Vector2(150f, 78f);
                    brt.anchoredPosition = new Vector2((col - 1) * 166f, -156f - row * 96f);

                    string label = isSpecial ? (key == "BtnDelete" ? "删除" : "重输") : key;
                    var t = NewText("Text", btn.transform, label, 34, Color.white);
                    Stretch(t);
                }
            }

            // ---- 关闭：Frame/BtnClose ----
            var close = NewImage("BtnClose", frame.transform, white, new Color(0.6f, 0.16f, 0.16f, 1f));
            close.GetComponent<Image>().raycastTarget = true;
            close.AddComponent<Button>();
            var crt = close.GetComponent<RectTransform>();
            crt.anchorMin = crt.anchorMax = new Vector2(0.5f, 0f);
            crt.pivot = new Vector2(0.5f, 0f);
            crt.sizeDelta = new Vector2(210f, 62f);
            crt.anchoredPosition = new Vector2(0f, 14f);
            var ct = NewText("Text", close.transform, "关闭", 36, Color.white);
            Stretch(ct);

            Directory.CreateDirectory(Path.GetDirectoryName(PREFAB));
            PrefabUtility.SaveAsPrefabAsset(root, PREFAB);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[LLJoin] 加入弹窗生成完成 -> " + PREFAB);
        }

        private static void Stretch(GameObject go)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static GameObject NewImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return go;
        }

        private static GameObject NewText(string name, Transform parent, string text, int size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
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
    }
}
