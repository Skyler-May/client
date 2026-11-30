// 大厅「搬运来的 4 款游戏」入口卡片生成器
//
// 背景：
//   GameList.prefab 里每个游戏入口是「克隆掼蛋」得到的，名字/图案都是烘焙贴图，
//   所以四个入口看起来一模一样。这里把它们重做成：
//       圆角底图（room_item_bg，9 宫格）+ 左侧游戏图标 + 右侧游戏名
//   以后有正式美术，只要替换 Assets/NiuMa/Game/CardIcons 下的同名图片即可。
//
// 重要（踩过的坑）：
//   1) 入口的卡片渲染在子节点 "Button" 上，不在入口节点本身；
//   2) 不能 SetActive(false) 隐藏它 —— GameEntry.Awake 依赖 Button/New、Button/Download、
//      Button/Progress 子节点，且点击交互也在这个节点上；只能关 Graphic.enabled；
//   3) GameList.prefab 在 Assets/NiuMa/Resources 下，会被烘焙进 webgl.data，
//      改完必须重打 WebGL player，只打 bundle 不生效。
//
// 用法：
//   Unity.exe -quit -batchmode -projectPath <client> \
//     -executeMethod NiuMa.EditorTools.CardGameEntryLabel.Apply -logFile -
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
        private const string CardBgPath = "Assets/NiuMa/Common/room_item_bg.png";
        private const string IconDir = "Assets/NiuMa/Game/CardIcons/";

        /// <summary>游戏 → 显示名</summary>
        private static readonly Dictionary<string, string> Alias = new Dictionary<string, string>
        {
            { "Landlord", "斗地主" },
            { "PaoDeKuai", "跑得快" },
            { "NiuNiu", "经典牛牛" },
            { "ZhejiangMahjong", "浙江麻将" },
        };

        /// <summary>游戏 → 卡片主色调</summary>
        private static readonly Dictionary<string, Color> Tint = new Dictionary<string, Color>
        {
            { "Landlord", new Color(0.24f, 0.45f, 0.85f, 1f) },
            { "PaoDeKuai", new Color(0.85f, 0.52f, 0.18f, 1f) },
            { "NiuNiu", new Color(0.50f, 0.33f, 0.78f, 1f) },
            { "ZhejiangMahjong", new Color(0.20f, 0.62f, 0.45f, 1f) },
        };

        private static string IconFile(string gameName)
        {
            switch (gameName)
            {
                case "Landlord": return "landlord_logo.png";
                case "PaoDeKuai": return "pao-de-kuai_logo.png";
                case "NiuNiu": return "niu-niu_logo.png";
                case "ZhejiangMahjong": return "zhejiang-mahjong_logo.png";
                default: return "";
            }
        }

        [MenuItem("NiuMa/Apply Card Game Entry Labels")]
        public static void Apply()
        {
            EnsureSprites();

            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            if (root == null)
            {
                Debug.LogError("[CardCardEntry] 无法加载 " + PrefabPath);
                return;
            }

            Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            if (font == null)
                Debug.LogWarning("[CardEntry] 未找到字体 " + FontPath + "，中文可能不显示");
            Sprite cardBg = AssetDatabase.LoadAssetAtPath<Sprite>(CardBgPath);

            var sb = new StringBuilder();
            int done = 0;

            foreach (var entry in root.GetComponentsInChildren<GameEntry>(true))
            {
                if (!Alias.ContainsKey(entry._gameName))
                    continue;

                string alias = Alias[entry._gameName];
                Color tint = Tint.ContainsKey(entry._gameName) ? Tint[entry._gameName] : Color.white;
                Sprite icon = AssetDatabase.LoadAssetAtPath<Sprite>(IconDir + IconFile(entry._gameName));

                entry._gameAlias = alias;

                // ---- 1) 卡片底：Button 子节点 ----
                Transform card = entry.transform.Find("Button");
                if (card == null)
                {
                    sb.AppendLine("[CardEntry] " + entry._gameName + " 缺少 Button 子节点，跳过");
                    continue;
                }
                card.gameObject.SetActive(true);
                var cardImg = card.GetComponent<Image>();
                if (cardImg == null)
                    cardImg = card.gameObject.AddComponent<Image>();
                if (cardBg != null)
                {
                    cardImg.sprite = cardBg;
                    cardImg.type = Image.Type.Sliced;   // 9 宫格，圆角不变形
                }
                cardImg.color = tint;
                cardImg.enabled = true;
                cardImg.raycastTarget = true;          // 保留点击

                // 关掉原生的角标/下载提示等，避免盖住新卡片
                for (int i = 0; i < card.childCount; i++)
                {
                    var c = card.GetChild(i);
                    if (c.name == "Icon" || c.name == "Name")
                        continue;
                    foreach (var g in c.GetComponents<Graphic>())
                        if (g != null) g.enabled = false;
                }

                // ---- 2) 左侧图标 ----
                var iconGo = EnsureChild(card, "Icon");
                var iconRt = iconGo.GetComponent<RectTransform>();
                iconRt.anchorMin = iconRt.anchorMax = new Vector2(0f, 0.5f);
                iconRt.pivot = new Vector2(0f, 0.5f);
                iconRt.anchoredPosition = new Vector2(14f, 0f);
                iconRt.sizeDelta = new Vector2(104f, 104f);
                var iconImg = iconGo.GetComponent<Image>();
                if (iconImg == null) iconImg = iconGo.AddComponent<Image>();
                iconImg.sprite = icon;
                iconImg.type = Image.Type.Simple;
                iconImg.preserveAspect = true;         // 关键：不拉伸变形
                iconImg.color = Color.white;
                iconImg.enabled = icon != null;
                iconImg.raycastTarget = false;
                iconGo.SetActive(true);

                // ---- 3) 右侧游戏名 ----
                var nameGo = EnsureChild(card, "Name");
                var nameRt = nameGo.GetComponent<RectTransform>();
                nameRt.anchorMin = Vector2.zero;
                nameRt.anchorMax = Vector2.one;
                nameRt.offsetMin = new Vector2(128f, 0f);   // 让开左侧图标
                nameRt.offsetMax = new Vector2(-10f, 0f);
                var txt = nameGo.GetComponent<Text>();
                if (txt == null) txt = nameGo.AddComponent<Text>();
                txt.font = font;
                txt.fontSize = 40;
                txt.fontStyle = FontStyle.Bold;
                txt.alignment = TextAnchor.MiddleCenter;
                txt.color = Color.white;
                txt.horizontalOverflow = HorizontalWrapMode.Overflow;
                txt.verticalOverflow = VerticalWrapMode.Overflow;
                txt.raycastTarget = false;
                txt.text = alias;
                nameGo.SetActive(true);

                // ---- 4) 清掉早前尝试留下的节点 ----
                foreach (var legacy in new[] { "Bg", "NameLabel" })
                {
                    var t = entry.transform.Find(legacy);
                    if (t != null) t.gameObject.SetActive(false);
                }

                done++;
                sb.AppendLine("[CardEntry] " + entry._gameName + " -> " + alias +
                    (icon == null ? "（图标缺失）" : ""));
            }

            Debug.Log(sb.ToString());
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            PrefabUtility.UnloadPrefabContents(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[CardEntry] done, updated=" + done);
        }

        private static GameObject EnsureChild(Transform parent, string name)
        {
            var t = parent.Find(name);
            if (t != null) return t.gameObject;
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        /// <summary>把 4 张卡片图与底图导入为 Sprite（首次运行时需要）</summary>
        private static void EnsureSprites()
        {
            AssetDatabase.Refresh();
            var paths = new List<string> { CardBgPath };
            foreach (var k in Alias.Keys)
                paths.Add(IconDir + IconFile(k));

            foreach (var p in paths)
            {
                var imp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (imp == null)
                {
                    Debug.LogWarning("[CardEntry] 图片未找到: " + p);
                    continue;
                }
                if (imp.textureType != TextureImporterType.Sprite)
                {
                    imp.textureType = TextureImporterType.Sprite;
                    imp.spriteImportMode = SpriteImportMode.Single;
                    imp.SaveAndReimport();
                    Debug.Log("[CardEntry] 已导入为 Sprite: " + p);
                }
            }
        }
    }
}
