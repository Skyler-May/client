// 再试一次生成：先调用 converter 的 OnEnable/Start，再调 jD2lxVptil，并打印异常栈定位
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
    public static class Psd2UIFormGenTry2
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
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var inst = PrefabUtility.InstantiatePrefab(asset) as GameObject;
                Component convComp = inst.GetComponentsInChildren<MonoBehaviour>(true).FirstOrDefault(c => c != null && c.GetType().FullName == convType.FullName);
                sb.AppendLine("conv=" + (convComp != null));
                if (convComp == null) { Debug.LogError(sb.ToString()); return; }

                // 先调用 OnEnable / Start
                foreach (var name in new[] { "OnEnable", "Start" })
                {
                    var mi = convType.GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                    if (mi == null) { sb.AppendLine(name + " not found"); continue; }
                    try { mi.Invoke(convComp, null); sb.AppendLine(name + " ok"); }
                    catch (Exception ex) { sb.AppendLine(name + " ERR: " + ex.InnerException?.Message); }
                }

                var gen = convType.GetMethod("jD2lxVptil", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                foreach (var args in new[]
                {
                    new object[] { inst, convComp, true, true },
                    new object[] { inst, convComp, true, false },
                    new object[] { inst, convComp, false, false },
                })
                {
                    try
                    {
                        var ret = gen.Invoke(null, args);
                        sb.AppendLine($"invoke a2={args[2]} a3={args[3]} -> {ret}");
                    }
                    catch (Exception ex)
                    {
                        var inner = ex.InnerException ?? ex;
                        sb.AppendLine($"invoke a2={args[2]} a3={args[3]} ERR {inner.GetType().Name}: {inner.Message}");
                        var st = (inner.StackTrace ?? "").Split('\n').Take(6);
                        foreach (var l in st) sb.AppendLine("     " + l.Trim());
                    }
                }
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                sb.AppendLine("all landlord assets: " + string.Join(" | ", AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/ArtSource/LandlordRoom/")).Select(p => p.Replace("Assets/ArtSource/LandlordRoom/", ""))));
            }
            catch (Exception ex) { sb.AppendLine("FATAL " + ex); }
            File.WriteAllText("E:/my-projects/tools/psd2uiform_gentry2.txt", sb.ToString(), Encoding.UTF8);
            Debug.Log("[GenTry2] done");
        }
    }
}
