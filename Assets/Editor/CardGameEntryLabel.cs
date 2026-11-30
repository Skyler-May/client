// 给大厅里「搬运来的 4 款游戏」入口补上正确的名字
//
// 背景：GameList.prefab 里的游戏名是**美术贴图**，不是 Text；
// 克隆掼蛋入口生成的新入口就全叫「经典掼蛋」。这里给它们叠加一个 Text 标签，
// 并打印节点结构，便于后续替换美术。
//
// 用法：Unity -quit -batchmode -projectPath <client> \
//         -executeMethod NiuMa.EditorTools.CardGameEntryLabel.Apply -logFile -
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace NiuMa.EditorTools
{
    public static class CardGameEntryLabel
    {
        private const string PrefabPath = "Assets/NiuMa/Resources/Prefabs/GameList.prefab";
        private const string FontPath = "Assets/NiuMa/Font/W120.ttf";

        private static readonly Dictionary<string, string> Alias = new Dictionary<string, string>
        {
            { "Landlord", "斗地主" },
            { "PaoDeKuai", "跑得快" },
            { "NiuNiu", "经典牛牛" },
            { "ZhejiangMahjong", "浙江麻将" },
        };

        /// <summary>游戏 → 图标文件名</summary>
        private static string IconFile(string gameName)
        {
            switch (gameName)
            {
                case "Landlord": return "landlord.png";
                case "PaoDeKuai": return "pao-de-kuai.png";
                case "NiuNiu": return "niu-niu.png";
                case "ZhejiangMahjong": return "zhejiang-mahjong.png";
                default: return "";
            }
        }
        /// <summary>递归关闭 Graphic 渲染（保留节点与 Button 交互）</summary>
        private static void DisableGraphics(Transform t)
        {
            foreach (var g in t.GetComponents<Graphic>())
            {
                if (g != null) g.enabled = false;
            }
            for (int i = 0; i < t.childCount; i++)
                DisableGraphics(t.GetChild(i));
        }
        [MenuItem("NiuMa/Apply Card Game Entry Labels")]
        public static void Apply()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            if (root == null)
            {
                Debug.LogError("[CardGameEntryLabel] 无法加载 " + PrefabPath);
                return;
            }

            // 先把 4 张卡片图导入为 Sprite，否则 LoadAssetAtPath<Sprite> 取不到
            AssetDatabase.Refresh();
            foreach (var gm in Alias.Keys)
            {
                string p = "Assets/NiuMa/Game/CardIcons/" + IconFile(gm);
                var imp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (imp == null)
                {
                    Debug.LogWarning("[CardGameEntryLabel] 图标未找到: " + p);
                    continue;
                }
                if (imp.textureType != TextureImporterType.Sprite || imp.spriteImportMode != SpriteImportMode.Single)
                {
                    imp.textureType = TextureImporterType.Sprite;
                    imp.spriteImportMode = SpriteImportMode.Single;
                    imp.SaveAndReimport();
                    Debug.Log("[CardGameEntryLabel] 已导入为 Sprite: " + p);
                }
            }
            Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            if (font == null)
                Debug.LogWarning("[CardGameEntryLabel] 未找到字体 " + FontPath + "，中文可能不显示");

            var sb = new StringBuilder();
            int done = 0;

            foreach (var entry in root.GetComponentsInChildren<GameEntry>(true))
            {
                if (!Alias.ContainsKey(entry._gameName))
                    continue;

                string alias = Alias[entry._gameName];
                entry._gameAlias = alias;

                // 打印入口的子节点结构，便于以后替换美术
                sb.AppendLine("[CardGameEntryLabel] " + entry._gameName + " (" + entry.gameObject.name + ") 子节点:");
                var tr = entry.transform;
                for (int i = 0; i < tr.childCount; i++)
                {
                    var c = tr.GetChild(i);
                    sb.AppendLine("    - " + c.name + "  active=" + c.gameObject.activeSelf +
                        "  hasImage=" + (c.GetComponent<Image>() != null));
                }

                // 叠加名字标签（居中偏下）
                Transform existing = entry.transform.Find("NameLabel");
                GameObject go;
                if (existing != null)
                {
                    go = existing.gameObject;
                }
                else
                {
                    go = new GameObject("NameLabel", typeof(RectTransform));
                    go.transform.SetParent(entry.transform, false);
                }
                var rt = go.GetComponent<RectTransform>();
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.anchoredPosition = new Vector2(0f, 12f);
                rt.sizeDelta = new Vector2(260f, 56f);

                var text = go.GetComponent<Text>();
                if (text == null)
                    text = go.AddComponent<Text>();
                text.font = font;
                text.fontSize = 34;
                text.alignment = TextAnchor.MiddleCenter;
                text.color = Color.white;
                text.horizontalOverflow = HorizontalWrapMode.Overflow;
                text.verticalOverflow = VerticalWrapMode.Overflow;
                text.text = alias;

                // 美术暂时还是掼蛋的贴图（素材未提供），用不同色调区分，
                // 避免四个入口看起来完全一样。
                var img = entry.GetComponent<Image>();
                if (img == null) img = entry.GetComponentInChildren<Image>(true);
                if (img != null)
                {
                    Color tint;
                    switch (entry._gameName)
                    {
                        case "Landlord": tint = new Color(0.35f, 0.55f, 0.95f, 1f); break;
                        case "PaoDeKuai": tint = new Color(0.95f, 0.65f, 0.30f, 1f); break;
                        case "NiuNiu": tint = new Color(0.65f, 0.45f, 0.90f, 1f); break;
                        default: tint = new Color(0.35f, 0.80f, 0.60f, 1f); break;
                    }
                    img.color = tint;
                    sb.AppendLine("[CardGameEntryLabel] 色调 " + entry._gameName + " -> " + tint);
                }
                // 【关键】入口的卡片渲染原来就在 "Button" 子节点上。
                // 直接把它的 Image 换成游戏图标并重新启用，比新增节点可靠。
                var btnChild = entry.transform.Find("Button");
                Sprite iconSprite2 = AssetDatabase.LoadAssetAtPath<Sprite>(
                    "Assets/NiuMa/Game/CardIcons/" + IconFile(entry._gameName));
                if (btnChild != null && iconSprite2 != null)
                {
                    // 该节点在早前的尝试中被 SetActive(false) 过，必须重新激活才能渲染
                    btnChild.gameObject.SetActive(true);
                    var bi = btnChild.GetComponent<Image>();
                    if (bi != null)
                    {
                        bi.sprite = iconSprite2;
                        bi.type = Image.Type.Simple;
                        bi.color = Color.white;
                        bi.enabled = true;
                    }
                    // 角标/下载提示等子节点保持隐藏
                    for (int k = 0; k < btnChild.childCount; k++)
                    {
                        var g2 = btnChild.GetChild(k).GetComponent<Graphic>();
                        if (g2 != null) g2.enabled = false;
                    }
                    sb.AppendLine("[CardGameEntryLabel] 卡片图已换成图标: " + entry._gameName);
                }
                // 隐藏该入口里烘焙的掼蛋美术（名字/图案都是贴图），只保留色调底与名字标签。
                // 子节点结构先打印出来，便于以后替换正式素材。
                for (int ci = 0; ci < entry.transform.childCount; ci++)
                {
                    var ch = entry.transform.GetChild(ci);
                    var graphic = ch.GetComponent<Graphic>();
                    sb.AppendLine("[CardGameEntryLabel]   子节点: " + ch.name +
                        " active=" + ch.gameObject.activeSelf +
                        (graphic != null ? (" graphic=" + graphic.GetType().Name) : ""));
                    if (ch.name == "NameLabel")
                        continue;
                    if (graphic != null)
                    {
                        // 只关闭渲染，不禁用节点：Button 的点击交互通常挂在这些节点上，
                        // SetActive(false) 会让入口点不动。
                        if (ch.name != "Button") DisableGraphics(ch);
                        sb.AppendLine("[CardGameEntryLabel]   已隐藏烘焙美术: " + ch.name);
                    }
                }
                // 补一个卡片底（原来底框在烘焙节点里，隐藏后会变成只有文字）
                Transform bgTr = entry.transform.Find("Bg");
                GameObject bg;
                if (bgTr != null) bg = bgTr.gameObject;
                else
                {
                    bg = new GameObject("Bg", typeof(RectTransform));
                    bg.transform.SetParent(entry.transform, false);
                    bg.transform.SetAsLastSibling();   // 放到最上层，避免被同层其它渲染挡住
                }
                var brt = bg.GetComponent<RectTransform>();
                brt.anchorMin = Vector2.zero;
                brt.anchorMax = Vector2.one;
                brt.offsetMin = Vector2.zero;
                brt.offsetMax = Vector2.zero;
                var bimg = bg.GetComponent<Image>();
                if (bimg == null) bimg = bg.AddComponent<Image>();
                // 有正式美术前，先用游戏图标当卡片图（图标自带圆角与名字）
                string iconPath = "Assets/NiuMa/Game/CardIcons/" + IconFile(entry._gameName);
                var iconSprite = AssetDatabase.LoadAssetAtPath<Sprite>(iconPath);
                if (iconSprite != null)
                {
                    bimg.sprite = iconSprite;
                    bimg.type = Image.Type.Simple;
                    bimg.preserveAspect = false;
                }
                else
                {
                    var white = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/NiuMa/Game/Common/ui_white.png");
                    if (white != null) { bimg.sprite = white; bimg.type = Image.Type.Sliced; }
                }
                Color bgTint;
                switch (entry._gameName)
                {
                    case "Landlord": bgTint = new Color(0.20f, 0.38f, 0.72f, 0.95f); break;
                    case "PaoDeKuai": bgTint = new Color(0.72f, 0.45f, 0.15f, 0.95f); break;
                    case "NiuNiu": bgTint = new Color(0.42f, 0.28f, 0.65f, 0.95f); break;
                    default: bgTint = new Color(0.18f, 0.55f, 0.42f, 0.95f); break;
                }
                bimg.color = (iconSprite != null) ? Color.white : bgTint;
                bimg.raycastTarget = false;   // 不拦截点击
                bg.SetActive(false);   // 统一改用 Button 子节显示卡片图
                // 图标里已经包含游戏名，隐藏叠加的文字标签，避免重名
                var lbl = entry.transform.Find("NameLabel");
                if (lbl != null && iconSprite != null) lbl.gameObject.SetActive(false);
                done++;
                sb.AppendLine("[CardGameEntryLabel] 已设置 " + entry._gameName + " -> " + alias);
            }

            Debug.Log(sb.ToString());
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            PrefabUtility.UnloadPrefabContents(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[CardGameEntryLabel] done, updated=" + done);
        }
    }
}
