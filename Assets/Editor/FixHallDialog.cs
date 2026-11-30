// 修复：大厅登录后 DlgEmail 弹窗默认显示且难以关闭
//
// 现状：Hall.prefab 里 Hall/Canvas/Popups/DlgEmail 的 m_IsActive = 1，
//       而它的内容只有 Title/BtnClose/Bottom 三个空壳节点（邮件功能未实现），
//       登录进大厅就会挡住界面。
// 修复：把该节点在预制体里设为未激活，改为点击「邮件」按钮时才显示。
//
// 用法：Unity -quit -batchmode -projectPath <client> \
//         -executeMethod NiuMa.EditorTools.FixHallDialog.HideEmailDialog -logFile -
using UnityEditor;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class FixHallDialog
    {
        private const string PrefabPath = "Assets/NiuMa/Resources/Prefabs/Hall.prefab";

        [MenuItem("NiuMa/Fix Hall Dialog (hide DlgEmail by default)")]
        public static void HideEmailDialog()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            if (root == null)
            {
                Debug.LogError("[FixHallDialog] 无法加载 " + PrefabPath);
                return;
            }

            Transform dlg = FindDeep(root.transform, "DlgEmail");
            if (dlg == null)
            {
                Debug.LogError("[FixHallDialog] 找不到 DlgEmail");
                PrefabUtility.UnloadPrefabContents(root);
                return;
            }

            bool before = dlg.gameObject.activeSelf;
            dlg.gameObject.SetActive(false);
            Debug.Log("[FixHallDialog] DlgEmail activeSelf: " + before + " -> false");

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            PrefabUtility.UnloadPrefabContents(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[FixHallDialog] done");
        }

        private static Transform FindDeep(Transform t, string name)
        {
            if (t.name == name) return t;
            for (int i = 0; i < t.childCount; i++)
            {
                var r = FindDeep(t.GetChild(i), name);
                if (r != null) return r;
            }
            return null;
        }
    }
}
