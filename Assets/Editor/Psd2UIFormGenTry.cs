// 尝试直接调用插件生成预制体核心方法：Psd2UIFormConverter.jD2lxVptil(Object, converter, bool, bool)
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NiuMa.EditorTools
{
    public static class Psd2UIFormGenTry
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
                // 先尝试：不实例化的直接对资产根对象调用
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(EDITOR_PREFAB);
                sb.AppendLine("asset=" + (asset != null));
                if (asset == null) { Debug.LogError(sb.ToString()); return; }

                // 实例化到临时场景
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var inst = PrefabUtility.InstantiatePrefab(asset) as GameObject;
                sb.AppendLine("inst=" + (inst != null));
                if (inst == null) { Debug.LogError(sb.ToString()); return; }

                // 找 converter 组件（InstanceID 对应类型）
                var comps = inst.GetComponentsInChildren<MonoBehaviour>(true);
                sb.AppendLine("monos=" + comps.Length);
                Component convComp = null;
                foreach (var c in comps)
                {
                    if (c == null) continue;
                    var t = c.GetType();
                    if (t.FullName == convType.FullName) { convComp = c; break; }
                }
                sb.AppendLine("convComp=" + (convComp != null) + (convComp != null ? " type=" + convComp.GetType().Name : ""));
                if (convComp == null)
                {
                    // 枚举一下前几个组件类型
                    foreach (var c in comps.Take(5).Where(x => x != null))
                        sb.AppendLine("  mono: " + c.GetType().FullName);
                    Debug.LogError(sb.ToString());
                    return;
                }

                var gen = convType.GetMethod("jD2lxVptil", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                sb.AppendLine("gen=" + (gen != null) + " params=" + (gen != null ? string.Join(",", gen.GetParameters().Select(p => p.ParameterType.Name)) : ""));

                var before = AssetDatabase.GetAllAssetPaths().Length;
                // 方案A：选中实例根节点，再走插件的菜单入口（validate 会判断它是不是 Psd2UIFormConverter）
                var menu = convType.GetMethod("Psd2UIFormPrefabMenu", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                var validate = convType.GetMethod("ValidatePsd2UIFormPrefabMenu", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                Selection.activeObject = inst;
                sb.AppendLine("select inst validate=" + (validate != null ? validate.Invoke(null, null) : "no"));
                try { menu.Invoke(null, null); sb.AppendLine("menu invoked on inst"); AssetDatabase.SaveAssets(); AssetDatabase.Refresh(); }
                catch (Exception ex) { sb.AppendLine("menu ERR: " + ex.Message + " | " + (ex.InnerException != null ? ex.InnerException.Message : "")); }
                // 方案B：选中 converter 组件
                Selection.activeObject = convComp;
                sb.AppendLine("select convComp validate=" + (validate != null ? validate.Invoke(null, null) : "no"));
                try { menu.Invoke(null, null); sb.AppendLine("menu invoked on convComp"); AssetDatabase.SaveAssets(); AssetDatabase.Refresh(); }
                catch (Exception ex) { sb.AppendLine("menu ERR2: " + ex.Message + " | " + (ex.InnerException != null ? ex.InnerException.Message : "")); }
                foreach (var args in new[]
                {
                    new object[] { inst, convComp, true, true },
                })
                {
                    try
                    {
                        var ret = gen.Invoke(null, args);
                        sb.AppendLine("invoke args0=" + (args[0] is GameObject ? "go" : "asset") + " a2=" + args[2] + " a3=" + args[3] + " -> " + ret);
                        AssetDatabase.SaveAssets();
                        AssetDatabase.Refresh();
                    }
                    catch (Exception ex)
                    {
                        sb.AppendLine("invoke ERR: " + ex.ToString().Split('\n')[0] + " | inner=" + (ex.InnerException != null ? ex.InnerException.Message : ""));
                    }
                }
                var after = AssetDatabase.GetAllAssetPaths();
                sb.AppendLine("assetPaths before=" + before + " after=" + after.Length);
                var added = after.Where(p => p.StartsWith("Assets/ArtSource/LandlordRoom/") || p.Contains("LandlordRoom")).Take(30).ToList();
                sb.AppendLine("landlord assets: " + string.Join(" | ", added));
            }
            catch (Exception ex)
            {
                sb.AppendLine("FATAL " + ex.ToString());
            }
            File.WriteAllText("E:/my-projects/tools/psd2uiform_gentry.txt", sb.ToString(), Encoding.UTF8);
            Debug.Log("[GenTry] " + sb.ToString());
        }
    }
}
