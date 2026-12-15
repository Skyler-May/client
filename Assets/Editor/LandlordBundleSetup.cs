using UnityEditor;
using UnityEngine;

namespace NiuMa.EditorTools
{
    /// <summary>
    /// 为斗地主资源设置 AssetBundle 名称（prefabs/landlord.ab）
    /// 与现有游戏保持一致（如 prefabs/lackey.ab）
    /// 牌桌预制体在新版 PSD 流程下位于 Assets/NiuMa/Game/Landlord/RoomPrefab/，图片在 RoomArt/（由预制体依赖自动入包，这里一并显式归包）
    /// </summary>
    public static class LandlordBundleSetup
    {
        private const string BundleName = "prefabs/landlord.ab";

        [MenuItem("NiuMa/Landlord/Setup AssetBundle")]
        public static void Setup()
        {
            string[] prefabs =
            {
                "Assets/NiuMa/Resources/Prefabs/Game/Landlord/Hall.prefab",
                "Assets/NiuMa/Resources/Prefabs/Game/Landlord/RoomItem.prefab",
                "Assets/NiuMa/Game/Landlord/RoomPrefab/Room.prefab"
            };
            foreach (string p in prefabs)
                Assign(p);

            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/NiuMa/Game/Landlord/RoomArt" }))
                Assign(AssetDatabase.GUIDToAssetPath(guid));

            Assign("Assets/NiuMa/Game/Landlord/ui_white.png");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[LandlordBundleSetup] bundle name assigned: " + BundleName);
        }

        private static void Assign(string path)
        {
            var importer = AssetImporter.GetAtPath(path);
            if (importer == null)
            {
                Debug.LogWarning("[LandlordBundleSetup] missing asset: " + path);
                return;
            }
            if (importer.assetBundleName == BundleName)
                return;
            importer.assetBundleName = BundleName;
            importer.SaveAndReimport();
            Debug.Log("[LandlordBundleSetup] " + path + " -> " + BundleName);
        }
    }
}
