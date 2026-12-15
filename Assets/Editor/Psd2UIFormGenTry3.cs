// 按插件真实流程：先打开 Prefab Stage → 再调用生成
using System;
using System.Linq;
using System.Reflection;
using System.Text;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class Psd2UIFormGenTry3
    {
        private const string EDITOR_PREFAB = "Assets/ArtSource/LandlordRoom/Room_UIFormEditor.prefab";

        public static void Run()
        {
            var asm = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name.IndexOf("psd2ugui", StringComparison.OrdinalIgnoreCase) >= 0);
            var convType = asm.GetType("UGF.EditorTools.Psd2UGUI.Psd2UIFormConverter");
            var sb = new StringBuilder();
            try
            {
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(EDITOR_PREFAB);

                // 1) 打开 prefab stage（插件内部方法）
                var open = convType.GetMethod("hOslC9H7Tr", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                sb.AppendLine("openMethod=" + (open != null));
                if (open != null)
                {
                    try { open.Invoke(null, new object[] { asset }); sb.AppendLine("open ok"); }
                    catch (Exception ex) { sb.AppendLine("open ERR: " + (ex.InnerException ?? ex).Message); }
                }

                var stage = PrefabStageUtility.GetCurrentPrefabStage();
                sb.AppendLine("stage=" + (stage != null ? stage.assetPath : "null"));
                if (stage == null) { Debug.LogError(sb.ToString()); return; }

                var contents = stage.prefabContentsRoot;
                var convComp = contents.GetComponentsInChildren<MonoBehaviour>(true).FirstOrDefault(c => c != null && c.GetType().FullName == convType.FullName);
                sb.AppendLine("conv=" + (convComp != null));

                foreach (var name in new[] { "OnEnable", "Start" })
                {
                    var mi = convType.GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                    if (mi != null)
                    {
                        try { mi.Invoke(convComp, null); sb.AppendLine(name + " ok"); }
                        catch (Exception ex) { sb.AppendLine(name + " ERR: " + (ex.InnerException ?? ex).Message); }
                    }
                }

                var gen = convType.GetMethod("jD2lxVptil", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                foreach (var args in new[]
                {
                    new object[] { contents, convComp, true, true },
                    new object[] { contents, convComp, true, false },
                })
                {
                    try { sb.AppendLine($"invoke a2={args[2]} a3={args[3]} -> {gen.Invoke(null, args)}"); }
                    catch (Exception ex)
                    {
                        var inner = ex.InnerException ?? ex;
                        sb.AppendLine($"invoke a2={args[2]} a3={args[3]} ERR {inner.GetType().Name}: {inner.Message}");
                        foreach (var l in (inner.StackTrace ?? "").Split('\n').Take(4)) sb.AppendLine("     " + l.Trim());
                    }
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                sb.AppendLine("assets: " + string.Join(" | ", AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/ArtSource/LandlordRoom/")).Select(p => p.Replace("Assets/ArtSource/LandlordRoom/", ""))));
            }
            catch (Exception ex) { sb.AppendLine("FATAL " + ex); }
            File.WriteAllText("E:/my-projects/tools/psd2uiform_gentry3.txt", sb.ToString(), Encoding.UTF8);
            Debug.Log("[GenTry3] done");
        }
    }
}
