// 导出预制体层级结构（节点路径/尺寸/贴图/文本），用于「照原厂结构」重做搬运游戏的界面。
//
// 用法：
//   Unity.exe -quit -batchmode -projectPath <client> \
//     -executeMethod NiuMa.EditorTools.DumpPrefabHierarchy.Dump -logFile <log>
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace NiuMa.EditorTools
{
    public static class DumpPrefabHierarchy
    {
        // 需要导出的预制体（原厂：掼蛋/标准麻将/百人牛牛；对照：我们生成的 4 款）
        private static readonly string[] Targets =
        {
            "Assets/NiuMa/Resources/Prefabs/Game/GuanDan/Hall.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/GuanDan/Room.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/Mahjong/Hall.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/Mahjong/Room.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/Niu100/Hall.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/Niu100/Room.prefab",
        };

        [MenuItem("NiuMa/Dump Prefab Hierarchy")]
        public static void Dump()
        {
            var sb = new StringBuilder();
            foreach (var path in Targets)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null)
                {
                    sb.AppendLine("### 缺失: " + path);
                    continue;
                }
                sb.AppendLine("### " + path);
                Walk(prefab.transform, 0, sb);
                sb.AppendLine();
            }
            var outFile = System.IO.Path.Combine(
                System.IO.Directory.GetCurrentDirectory(), "Docs", "prefab-hierarchy.txt");
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(outFile));
            System.IO.File.WriteAllText(outFile, sb.ToString(), new UTF8Encoding(false));
            Debug.Log("[DumpPrefab] 已写入 " + outFile + "，共 " + sb.Length + " 字符");
        }

        private static void Walk(Transform t, int depth, StringBuilder sb)
        {
            var rt = t as RectTransform;
            var img = t.GetComponent<Image>();
            var txt = t.GetComponent<Text>();
            var raw = t.GetComponent<RawImage>();

            sb.Append(new string(' ', depth * 2)).Append("- ").Append(t.name);
            if (!t.gameObject.activeSelf) sb.Append(" [inactive]");
            if (rt != null)
                sb.Append("  size=").Append(rt.sizeDelta.x.ToString("0")).Append("x").Append(rt.sizeDelta.y.ToString("0"));
            if (img != null)
            {
                sb.Append("  img=").Append(img.sprite != null ? img.sprite.name : "(null)");
                sb.Append(" type=").Append(img.type);
            }
            if (txt != null)
                sb.Append("  text=\"").Append(txt.text).Append("\" fontSize=").Append(txt.fontSize);
            if (raw != null)
                sb.Append("  raw=1");
            sb.AppendLine();

            for (int i = 0; i < t.childCount; i++)
                Walk(t.GetChild(i), depth + 1, sb);
        }
    }
}
