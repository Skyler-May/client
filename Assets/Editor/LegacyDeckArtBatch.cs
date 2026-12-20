// 重建 Common/Pokers 牌面预制体（新牌面整牌）。只改 UI 预制体，不改游戏逻辑。
// 用法：Unity.exe -quit -batchmode -executeMethod LegacyDeckArtBatch.RebuildCommonPokers
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class LegacyDeckArtBatch
{
    private const string PokersDir = "Assets/NiuMa/Resources/Prefabs/Common/Pokers";
    private const string CardsDir = "Assets/NiuMa/Game/CardShared/Cards";
    private const string BundleName = "prefabs/pokers.ab";

    private static readonly string[] PointPrefab = { "Ace", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Jack", "Queen", "King" };
    private static readonly string[] PointFile = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
    private static readonly string[] SuitFile = { "diamond", "club", "heart", "spade" };

    public static void RebuildCommonPokers()
    {
        Directory.CreateDirectory(PokersDir);
        // 之前删除 prefab 时保留的孤儿 meta 没有引用者，先清掉，让新 prefab 重新生成 meta
        foreach (var m in Directory.GetFiles(PokersDir, "*.prefab.meta"))
            File.Delete(m);
        AssetDatabase.Refresh();

        int n = 0;
        for (int p = 0; p < PointPrefab.Length; p++)
        {
            for (int s = 0; s < SuitFile.Length; s++)
            {
                if (CreateCardPrefab(PointPrefab[p] + (s + 1), PointFile[p] + "_" + SuitFile[s] + ".png"))
                    n++;
            }
        }
        if (CreateCardPrefab("Joker1", "joker_little.png")) n++;
        if (CreateCardPrefab("Joker2", "joker_big.png")) n++;
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[LegacyDeck] common pokers rebuilt: " + n);
    }

    // 房间 PSD 重新导出后，给 Room.prefab 根节点补回 LuaMessageBehaviour 并归包 prefabs/landlord.ab
    public static void PatchLandlordRoom()
    {
        const string path = "Assets/NiuMa/Game/Landlord/RoomPrefab/Room.prefab";
        AssetDatabase.Refresh();
        var root = PrefabUtility.LoadPrefabContents(path);
        if (root == null)
        {
            Debug.LogError("[LandlordRoom] prefab not found: " + path);
            return;
        }
        try
        {
            root.name = "Room";
            // PSD 里现在是全部可见；旧配置残留的 visible=false 会让部分节点导出成隐藏，这里统一打开（运行时由 Room.lua 按状态隐藏）
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                t.gameObject.SetActive(true);
            var lua = root.GetComponent<NiuMa.LuaMessageBehaviour>();
            if (lua == null) lua = root.AddComponent<NiuMa.LuaMessageBehaviour>();
            lua._luaScript = "Game.Landlord.Room";
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
        AssetDatabase.Refresh();
        var importer = AssetImporter.GetAtPath(path);
        if (importer != null)
        {
            importer.assetBundleName = "prefabs/landlord.ab";
            importer.SaveAndReimport();
        }
        Debug.Log("[LandlordRoom] patched LuaMessageBehaviour + bundle");
    }

    private static bool CreateCardPrefab(string prefabName, string cardPng)
    {
        string spritePath = CardsDir + "/" + cardPng;
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (sprite == null)
        {
            Debug.LogWarning("[LegacyDeck] sprite missing: " + spritePath);
            return false;
        }
        var go = new GameObject(prefabName, typeof(RectTransform));
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(127f, 181f);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;

        string path = PokersDir + "/" + prefabName + ".prefab";
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);

        var importer = AssetImporter.GetAtPath(path);
        if (importer != null)
        {
            importer.assetBundleName = BundleName;
            importer.SaveAndReimport();
        }
        return true;
    }
}
