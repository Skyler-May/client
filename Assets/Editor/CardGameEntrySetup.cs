// 在 GameList.prefab 里追加网狐移植游戏的入口（GameEntry）
//
// 背景：大厅入口不是配置，而是预制体里的 GameEntry 组件（_gameName / _gameAlias）。
// 现有只有 5 个（Game01..Game05：Mahjong/NiuNiu100/BiJi/Lackey/GuanDan），
// 斗地主/跑得快/经典牛牛/浙江麻将虽然已有预制体+Lua+bundle，但玩家点不到。
//
// 做法：克隆一个已有入口节点，改 _gameName/_gameAlias，按固定步长错开位置。
// 位置只是占位，最终布局请在编辑器里微调。
//
// 用法：Unity -quit -batchmode -projectPath <client> \
//         -executeMethod NiuMa.EditorTools.CardGameEntrySetup.AddEntries -logFile -
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class CardGameEntrySetup
    {
        private const string PrefabPath = "Assets/NiuMa/Resources/Prefabs/GameList.prefab";
        private const string TemplateNode = "Game05";     // GuanDan 作为克隆模板
        private const int TemplateOrder = 5;

        // 要追加的入口：gameName 必须与 Hall.lua 的 OnGameClick 分支一致
        private static readonly string[,] NewGames =
        {
            { "Landlord",        "斗地主" },
            { "PaoDeKuai",       "跑得快" },
            { "NiuNiu",          "经典牛牛" },
            { "ZhejiangMahjong", "浙江麻将" },
        };

        [MenuItem("NiuMa/Add Card Game Hall Entries")]
        public static void AddEntries()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            if (root == null)
            {
                Debug.LogError("[CardGameEntrySetup] 无法加载 " + PrefabPath);
                return;
            }

            // 模板节点不一定在根的第一层（可能挂在 Viewport/Content 下），
            // 因此按 GameEntry 组件里 _gameName == "GuanDan" 反查节点。
            Transform template = null;
            foreach (var e in root.GetComponentsInChildren<GameEntry>(true))
            {
                if (e._gameName == "GuanDan")
                {
                    template = e.transform;
                    break;
                }
            }
            if (template == null)
            {
                Debug.LogError("[CardGameEntrySetup] 找不到 GuanDan 入口作为模板");
                PrefabUtility.UnloadPrefabContents(root);
                return;
            }
            Debug.Log("[CardGameEntrySetup] 模板节点 = " + template.name);

            // 已存在的 gameName，避免重复添加
            var existing = new Dictionary<string, Transform>();
            foreach (var e in root.GetComponentsInChildren<GameEntry>(true))
                existing[e._gameName] = e.transform;

            int added = 0;
            for (int i = 0; i < NewGames.GetLength(0); i++)
            {
                string gameName = NewGames[i, 0];
                string alias = NewGames[i, 1];
                if (existing.ContainsKey(gameName))
                {
                    Debug.Log("[CardGameEntrySetup] 已存在，跳过: " + gameName);
                    continue;
                }

                var clone = Object.Instantiate(template.gameObject, template.parent);
                clone.name = "Game" + (TemplateOrder + 1 + i);
                var rt = clone.GetComponent<RectTransform>();
                var trt = template.GetComponent<RectTransform>();
                if (rt != null && trt != null)
                {
                    rt.anchorMin = trt.anchorMin;
                    rt.anchorMax = trt.anchorMax;
                    rt.pivot = trt.pivot;
                    rt.sizeDelta = trt.sizeDelta;
                    // 占位布局：在模板右侧依次排开，最终由美术在编辑器里调整
                    rt.anchoredPosition = trt.anchoredPosition + new Vector2(190f * (i + 1), 0f);
                }

                var entry = clone.GetComponent<GameEntry>();
                entry._gameName = gameName;
                entry._gameAlias = alias;

                added++;
                Debug.Log("[CardGameEntrySetup] 新增入口 " + clone.name + " -> "
                    + gameName + " (" + alias + ")");
            }

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            PrefabUtility.UnloadPrefabContents(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[CardGameEntrySetup] done, added=" + added);
        }
    }
}
