// 为网狐移植的几款游戏设置 AssetBundle 名称
//
// 约定与现有游戏一致：prefabs/<game>.ab
// 共用占位图 ui_white.png 放进 prefabs/common.ab（主清单已包含，启动即下载），
// 避免同一张图被三款游戏的包重复引用导致依赖复杂化。
//
// 用法：Unity -quit -batchmode -projectPath <client> \
//         -executeMethod NiuMa.EditorTools.CardGameBundleSetup.Setup -logFile -
using UnityEditor;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class CardGameBundleSetup
    {
        private static readonly string[] Games = { "PaoDeKuai", "NiuNiu", "ZhejiangMahjong" };

        [MenuItem("NiuMa/Build Card Game Bundles")]
        public static void Setup()
        {
            foreach (string game in Games)
            {
                string bundle = "prefabs/" + game.ToLowerInvariant() + ".ab";
                Assign("Assets/NiuMa/Resources/Prefabs/Game/" + game + "/Hall.prefab", bundle);
                Assign("Assets/NiuMa/Resources/Prefabs/Game/" + game + "/Room.prefab", bundle);
                Assign("Assets/NiuMa/Resources/Prefabs/Game/" + game + "/RoomItem.prefab", bundle);
            }

            // 共用占位图
            Assign("Assets/NiuMa/Game/Common/ui_white.png", "prefabs/common.ab");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[CardGameBundleSetup] done, games=" + Games.Length);
        }

        private static void Assign(string path, string bundleName)
        {
            var importer = AssetImporter.GetAtPath(path);
            if (importer == null)
            {
                Debug.LogWarning("[CardGameBundleSetup] missing asset: " + path);
                return;
            }
            if (importer.assetBundleName == bundleName)
            {
                Debug.Log("[CardGameBundleSetup] already " + bundleName + " : " + path);
                return;
            }
            importer.assetBundleName = bundleName;
            importer.SaveAndReimport();
            Debug.Log("[CardGameBundleSetup] " + bundleName + " <- " + path);
        }
    }
}
