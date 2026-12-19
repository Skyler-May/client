// 把 Common/Pokers 54 个旧牌面预制体的图换成新牌面（根 Image 指向 CardShared/Cards 新整牌，子节点停用）。
// 只改 UI 预制体，不改任何游戏逻辑。用法：Unity.exe -quit -batchmode -executeMethod LegacyDeckArtBatch.UpdateCommonPokers
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class LegacyDeckArtBatch
{
    private const string PokersDir = "Assets/NiuMa/Resources/Prefabs/Common/Pokers";
    private const string CardsDir = "Assets/NiuMa/Game/CardShared/Cards";

    public static void UpdateCommonPokers()
    {
        var files = Directory.GetFiles(PokersDir, "*.prefab");
        int n = 0;
        foreach (var f in files)
        {
            string path = f.Replace('\\', '/');
            string name = Path.GetFileNameWithoutExtension(path);
            string cardName;
            if (name.StartsWith("Joker"))
            {
                cardName = name == "Joker1" ? "joker_little" : "joker_big";
            }
            else
            {
                char suit = name[name.Length - 1];
                string point = name.Substring(0, name.Length - 1);
                cardName = PointName(point) + "_" + SuitName(suit);
            }
            string cardPath = CardsDir + "/" + cardName + ".png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(cardPath);
            if (sprite == null)
            {
                Debug.LogWarning("[LegacyDeck] sprite missing: " + cardPath);
                continue;
            }
            var contents = PrefabUtility.LoadPrefabContents(path);
            var img = contents.GetComponent<Image>();
            if (img == null)
            {
                Debug.LogWarning("[LegacyDeck] no root Image: " + name);
                PrefabUtility.UnloadPrefabContents(contents);
                continue;
            }
            img.sprite = sprite;
            img.preserveAspect = true;
            img.enabled = true;
            for (int i = 0; i < contents.transform.childCount; i++)
                contents.transform.GetChild(i).gameObject.SetActive(false);
            PrefabUtility.SaveAsPrefabAsset(contents, path);
            PrefabUtility.UnloadPrefabContents(contents);
            n++;
        }
        Debug.Log("[LegacyDeck] common pokers updated: " + n);
        AssetDatabase.Refresh();
    }

    private static string PointName(string p)
    {
        switch (p)
        {
            case "Ace": return "A";
            case "Two": return "2";
            case "Three": return "3";
            case "Four": return "4";
            case "Five": return "5";
            case "Six": return "6";
            case "Seven": return "7";
            case "Eight": return "8";
            case "Nine": return "9";
            case "Ten": return "10";
            case "Jack": return "J";
            case "Queen": return "Q";
            case "King": return "K";
            default: return p;
        }
    }

    private static string SuitName(char s)
    {
        switch (s)
        {
            case '1': return "diamond";
            case '2': return "club";
            case '3': return "heart";
            default: return "spade";
        }
    }
}
