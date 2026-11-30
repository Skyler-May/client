// 诊断：检查大厅预制体里 DlgEmail 的真实层级，以及关闭按钮能否按 "Frame/BtnClose" 找到
// 用法：Unity -quit -batchmode -projectPath <client> \
//         -executeMethod NiuMa.EditorTools.InspectHallDialog.Run -logFile -
using System.Text;
using UnityEditor;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class InspectHallDialog
    {
        [MenuItem("NiuMa/Inspect Hall Dialog")]
        public static void Run()
        {
            const string path = "Assets/NiuMa/Resources/Prefabs/Hall.prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            if (root == null)
            {
                Debug.LogError("[InspectHallDialog] 无法加载 " + path);
                return;
            }

            Transform dlg = FindDeep(root.transform, "DlgEmail");
            if (dlg == null)
            {
                Debug.LogError("[InspectHallDialog] 找不到 DlgEmail");
                PrefabUtility.UnloadPrefabContents(root);
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("[InspectHallDialog] DlgEmail path = " + GetPath(dlg));
            sb.AppendLine("[InspectHallDialog] activeSelf = " + dlg.gameObject.activeSelf);

            Transform direct = dlg.Find("Frame/BtnClose");
            sb.AppendLine("[InspectHallDialog] Find(\"Frame/BtnClose\") = " + (direct == null ? "NULL" : "OK"));

            int closeCount = 0;
            var children = dlg.GetComponentsInChildren<Transform>(true);
            foreach (var t in children)
            {
                if (t.name.StartsWith("BtnClose"))
                {
                    closeCount++;
                    sb.AppendLine("[InspectHallDialog] 找到关闭按钮: " + GetPath(t));
                }
            }
            sb.AppendLine("[InspectHallDialog] BtnClose 数量 = " + closeCount);

            // 打印两层结构
            sb.AppendLine("[InspectHallDialog] 结构:");
            Dump(dlg, 1, sb);

            Debug.Log(sb.ToString());
            PrefabUtility.UnloadPrefabContents(root);
        }

        private static void Dump(Transform t, int depth, StringBuilder sb)
        {
            sb.AppendLine(new string(' ', depth * 2) + "- " + t.name +
                (t.gameObject.activeSelf ? "" : " [inactive]"));
            if (depth >= 3) return;
            for (int i = 0; i < t.childCount; i++)
                Dump(t.GetChild(i), depth + 1, sb);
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

        private static string GetPath(Transform t)
        {
            string p = t.name;
            var cur = t.parent;
            while (cur != null) { p = cur.name + "/" + p; cur = cur.parent; }
            return p;
        }
    }
}
