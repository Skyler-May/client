// 反射枚举 + IL 字符串扫描：找到插件“生成UIForm”按钮调用的方法
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class PluginIlScan
    {
        private static readonly string[] Needles = { "生成UIForm", "生成 UIForm", "UIForm", "生成预制体", "导出Images", "GenerateUIForm" };

        public static void Run()
        {
            var asm = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name.IndexOf("psd2ugui", StringComparison.OrdinalIgnoreCase) >= 0);
            var sb = new StringBuilder();
            var conv = asm.GetType("UGF.EditorTools.Psd2UGUI.Psd2UIFormConverter");
            var insp = asm.GetType("UGF.EditorTools.Psd2UGUI.Psd2UIFormConverterInspector");

            // 枚举值
            foreach (var en in new[] { "UGF.EditorTools.Psd2UGUI.GUIType", "UGF.EditorTools.Psd2UGUI.PsdLayerType", "UGF.EditorTools.Psd2UGUI.UIStringKey" })
            {
                var t = asm.GetType(en);
                if (t == null) continue;
                sb.AppendLine("ENUM " + en);
                foreach (var f in t.GetFields(BindingFlags.Public | BindingFlags.Static))
                    sb.AppendLine("  " + f.Name + "=" + f.GetRawConstantValue());
            }

            // IL 扫描
            foreach (var type in new[] { conv, insp })
            {
                if (type == null) continue;
                sb.AppendLine("=== IL " + type.FullName);
                foreach (var m in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    byte[] il;
                    try { il = m.GetMethodBody()?.GetILAsByteArray(); } catch { continue; }
                    if (il == null) continue;
                    var strings = new List<string>();
                    for (int i = 0; i + 4 < il.Length; i++)
                    {
                        if (il[i] != 0x72) continue;
                        int token = BitConverter.ToInt32(il, i + 1);
                        try
                        {
                            var s = m.Module.ResolveString(token);
                            if (s != null) strings.Add(s);
                        }
                        catch { }
                    }
                    var hits = strings.Where(s => s.IndexOf("生成", StringComparison.Ordinal) >= 0 || s.IndexOf("UIForm", StringComparison.OrdinalIgnoreCase) >= 0 || s.IndexOf("导出", StringComparison.Ordinal) >= 0).Distinct().ToArray();
                    if (hits.Length > 0)
                        sb.AppendLine("  METHOD " + m.Name + " :: " + string.Join(" | ", hits.Select(s => s.Replace("\n", " ").Substring(0, Math.Min(60, s.Length)))));
                }
            }

            var outPath = "E:/my-projects/tools/psd2uiform_ilscan.txt";
            File.WriteAllText(outPath, sb.ToString(), Encoding.UTF8);
            Debug.Log("[IlScan] written " + outPath + " lines=" + sb.ToString().Split('\n').Length);
        }
    }
}
