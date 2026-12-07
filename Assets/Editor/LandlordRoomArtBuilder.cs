// 按美术 PSD 切片清单生成斗地主牌桌预制体
//
// 输入：Assets/NiuMa/Game/Landlord/room_art/manifest.json（由 tools/psd_slice2.py 生成）
//   - pixel/shape 层 → Image（用切片 PNG）
//   - text 层        → Unity Text（文字不进图片，字号/颜色取 PSD 元数据）
// 输出：Assets/NiuMa/Resources/Prefabs/Game/Landlord/Room.prefab
//
// 坐标换算：PSD 左上原点 → Unity 中心原点，y 轴翻转。
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace NiuMa.EditorTools
{
    public static class LandlordRoomArtBuilder
    {
        private const string ART_DIR = "Assets/NiuMa/Game/Landlord/room_art";
        private const string RES_DIR = "Assets/NiuMa/Resources/LandlordRoomArt";
        private const string MANIFEST = ART_DIR + "/manifest.json";
        private const string PREFAB = "Assets/NiuMa/Resources/Prefabs/Game/Landlord/Room.prefab";
        private const string FONT_PATH = "Assets/NiuMa/Font/W120.ttf";

        [Serializable]
        private class LayerInfo
        {
            public string name;
            public string group;
            public string kind;
            public int[] bbox;
            public int[] size;
            public bool visible;
            public int opacity;
            public string file;
            public string text;
            public float font_size;
            public float[] color;
        }

        [Serializable]
        private class Manifest
        {
            public string source;
            public int width;
            public int height;
            public LayerInfo[] layers;
        }

        /// 把切片 PNG 归到斗地主的 bundle（prefabs/landlord.ab），否则运行时会丢图
        [MenuItem("NiuMa/Assign Landlord Art Bundles")]
        public static void AssignBundles()
        {
            var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { ART_DIR, RES_DIR });
            int n = 0;
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path);
                if (importer == null) continue;
                if (importer.assetBundleName != "prefabs/landlord.ab")
                {
                    importer.assetBundleName = "prefabs/landlord.ab";
                    n++;
                }
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[LLArt] 已把 {n} 张切片归入 prefabs/landlord.ab");
        }

        [MenuItem("NiuMa/Build Landlord Room From PSD")]
        public static void Build()
        {
            var json = File.ReadAllText(MANIFEST);
            var manifest = JsonUtility.FromJson<Manifest>(json);
            if (manifest == null || manifest.layers == null)
            {
                Debug.LogError("[LLArt] manifest 解析失败");
                return;
            }

            EnsureSpriteImport();

            var font = AssetDatabase.LoadAssetAtPath<Font>(FONT_PATH);
            int W = manifest.width, H = manifest.height;

            var root = new GameObject("Room", typeof(RectTransform));
            var rootRt = root.GetComponent<RectTransform>();
            rootRt.anchorMin = rootRt.anchorMax = new Vector2(0.5f, 0.5f);
            rootRt.pivot = new Vector2(0.5f, 0.5f);
            rootRt.sizeDelta = new Vector2(W, H);
            rootRt.anchoredPosition = Vector2.zero;

            // 关键：挂 Lua 消息脚本组件，否则预制体只是静态 UI，Room.lua 不会运行
            var behaviour = root.AddComponent<NiuMa.LuaMessageBehaviour>();
            behaviour._luaScript = "Game.Landlord.Room";   // 与 Hall 一致：点号分隔
            // 必须是空数组而不是 null：Awake 里会 foreach(_injections)，null 会抛 NRE
            behaviour._injections = new NiuMa.Injection[0];

            var byPath = new Dictionary<string, Transform>();
            byPath[""] = root.transform;

            int images = 0, texts = 0, skipped = 0;
            foreach (var layer in manifest.layers)
            {
                if (layer.kind == "group")
                {
                    // 组只用作层级容器，坐标不参与（子节点用绝对坐标）
                    var parent = Resolve(byPath, layer.group);
                    var go = new GameObject(layer.name, typeof(RectTransform));
                    go.transform.SetParent(parent, false);
                    var rt = go.GetComponent<RectTransform>();
                    rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.sizeDelta = new Vector2(Mathf.Max(1, layer.size[0]), Mathf.Max(1, layer.size[1]));
                    rt.anchoredPosition = ToUnity(layer.bbox, W, H);
                    byPath[Path.Combine(layer.group, layer.name).Replace('\\', '/')] = go.transform;
                    continue;
                }

                var parentT = Resolve(byPath, layer.group);
                var rect = new Vector2(Mathf.Max(1, layer.size[0]), Mathf.Max(1, layer.size[1]));

                if (layer.kind == "text")
                {
                    var go = new GameObject(layer.name, typeof(RectTransform));
                    go.transform.SetParent(parentT, false);
                    var rt = go.GetComponent<RectTransform>();
                    rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.sizeDelta = rect;
                    rt.anchoredPosition = ToUnity(layer.bbox, W, H);

                    var t = go.AddComponent<Text>();
                    t.font = font;
                    t.fontSize = Mathf.Max(12, Mathf.RoundToInt(layer.font_size > 0 ? layer.font_size * 1.0f : rect.y * 0.72f));
                    t.text = string.IsNullOrEmpty(layer.text) ? layer.name : layer.text;
                    t.alignment = TextAnchor.MiddleCenter;
                    t.horizontalOverflow = HorizontalWrapMode.Overflow;
                    t.verticalOverflow = VerticalWrapMode.Overflow;
                    t.raycastTarget = false;
                    t.color = ToColor(layer.color);
                    texts++;
                    continue;
                }

                if (string.IsNullOrEmpty(layer.file))
                {
                    skipped++;
                    continue;
                }

                var spritePath = ART_DIR + "/" + layer.file.Replace('\\', '/');
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                if (sprite == null)
                {
                    Debug.LogWarning("[LLArt] 找不到 sprite: " + spritePath);
                    skipped++;
                    continue;
                }

                var imgGo = new GameObject(layer.name, typeof(RectTransform));
                imgGo.transform.SetParent(parentT, false);
                var irt = imgGo.GetComponent<RectTransform>();
                irt.anchorMin = irt.anchorMax = new Vector2(0.5f, 0.5f);
                irt.pivot = new Vector2(0.5f, 0.5f);
                irt.sizeDelta = rect;
                irt.anchoredPosition = ToUnity(layer.bbox, W, H);

                var img = imgGo.AddComponent<Image>();
                img.sprite = sprite;
                img.preserveAspect = false;
                img.raycastTarget = false;
                var c = img.color;
                c.a = layer.visible ? 1f : 1f;
                img.color = c;

                imgGo.SetActive(layer.visible);
                images++;
            }

            // 根节点挂 CanvasRenderer 无关；保存预制体
            Directory.CreateDirectory(Path.GetDirectoryName(PREFAB));
            PrefabUtility.SaveAsPrefabAsset(root, PREFAB);
            UnityEngine.Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[LLArt] Room 预制体生成完成 images={images} texts={texts} skipped={skipped} -> {PREFAB}");
        }

        private static Transform Resolve(Dictionary<string, Transform> map, string groupPath)
        {
            if (string.IsNullOrEmpty(groupPath)) return map[""];
            groupPath = groupPath.Replace('\\', '/');
            if (map.TryGetValue(groupPath, out var t)) return t;
            // 逐级兜底创建
            var parts = groupPath.Split('/');
            var cur = map[""];
            var acc = "";
            foreach (var p in parts)
            {
                acc = string.IsNullOrEmpty(acc) ? p : acc + "/" + p;
                if (!map.TryGetValue(acc, out var next))
                {
                    var go = new GameObject(p, typeof(RectTransform));
                    go.transform.SetParent(cur, false);
                    var rt = go.GetComponent<RectTransform>();
                    rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.sizeDelta = Vector2.zero;
                    rt.anchoredPosition = Vector2.zero;
                    next = go.transform;
                    map[acc] = next;
                }
                cur = next;
            }
            return cur;
        }

        private static Vector2 ToUnity(int[] bbox, int W, int H)
        {
            float w = bbox[2] - bbox[0];
            float h = bbox[3] - bbox[1];
            float cx = bbox[0] + w * 0.5f;
            float cy = bbox[1] + h * 0.5f;
            return new Vector2(cx - W * 0.5f, H * 0.5f - cy);
        }

        private static Color ToColor(float[] rgb)
        {
            if (rgb != null && rgb.Length >= 3)
                return new Color(rgb[0], rgb[1], rgb[2], 1f);
            return Color.white;
        }

        /// 把切片 PNG 设为 Sprite（单图、无压缩、中心轴），保证运行时能当 Image.sprite 用
        private static void EnsureSpriteImport()
        {
            var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { ART_DIR });
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                bool dirty = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePixelsPerUnit = 100f;
                    importer.mipmapEnabled = false;
                    importer.alphaIsTransparency = true;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    dirty = true;
                }
                if (dirty) importer.SaveAndReimport();
            }
        }
    }
}
