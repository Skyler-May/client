// 把指定预制体里所有 Text 的字体统一换成项目自带中文字体（W120）。
//
// 背景：生成的预制体（RoomItem 等）早期用了内置 Arial/LegacyRuntime 字体，
// WebGL 下没有中文字形 → 文字全部看不见（房间号、底注都不显示）。
//
// 用法：
//   Unity.exe -quit -batchmode -projectPath <client> \
//     -executeMethod NiuMa.EditorTools.FixPrefabFonts.Apply -logFile -
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace NiuMa.EditorTools
{
    public static class FixPrefabFonts
    {
        private const string FontPath = "Assets/NiuMa/Font/W120.ttf";

        private static readonly string[] Targets =
        {
            "Assets/NiuMa/Resources/Prefabs/Game/Landlord/RoomItem.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/Landlord/Hall.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/Landlord/Room.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/PaoDeKuai/RoomItem.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/PaoDeKuai/Hall.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/PaoDeKuai/Room.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/NiuNiu/RoomItem.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/NiuNiu/Hall.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/NiuNiu/Room.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/ZhejiangMahjong/RoomItem.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/ZhejiangMahjong/Hall.prefab",
            "Assets/NiuMa/Resources/Prefabs/Game/ZhejiangMahjong/Room.prefab",
        };

        [MenuItem("NiuMa/Fix Prefab Fonts (W120)")]
        public static void Apply()
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            if (font == null)
            {
                Debug.LogError("[FixFonts] 找不到字体 " + FontPath);
                return;
            }

            var sb = new StringBuilder();
            int files = 0, texts = 0;

            foreach (var path in Targets)
            {
                var root = PrefabUtility.LoadPrefabContents(path);
                if (root == null)
                {
                    sb.AppendLine("[FixFonts] 跳过（不存在）: " + path);
                    continue;
                }
                int changed = 0;
                foreach (var t in root.GetComponentsInChildren<Text>(true))
                {
                    if (t.font != font)
                    {
                        t.font = font;
                        changed++;
                    }
                }
                if (changed > 0)
                {
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                    files++;
                    texts += changed;
                }
                PrefabUtility.UnloadPrefabContents(root);
                sb.AppendLine("[FixFonts] " + path + " 修改 " + changed + " 个 Text");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            sb.AppendLine("[FixFonts] done, files=" + files + " texts=" + texts);
            Debug.Log(sb.ToString());
        }
    }
}
