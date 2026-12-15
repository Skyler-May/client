// 扫 UGUIParserEditor.OnInspectorGUI 的调用序列，找“生成UIForm/导出Images/AI识别”按钮对应的私有方法
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.IO;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class PluginIlScan5
    {
        public static void Run()
        {
            var asm = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name.IndexOf("psd2ugui", StringComparison.OrdinalIgnoreCase) >= 0);
            var sb = new StringBuilder();
            var types = new[] { "UGF.EditorTools.Psd2UGUI.UGUIParserEditor", "UGF.EditorTools.Psd2UGUI.Psd2UIFormConverterInspector" };
            foreach (var tn in types)
            {
                var t = asm.GetType(tn);
                if (t == null) continue;
                foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
                {
                    byte[] il;
                    try { il = m.GetMethodBody()?.GetILAsByteArray(); } catch { continue; }
                    if (il == null) continue;
                    if (m.Name != "OnInspectorGUI" && m.Name != "OnEnable") continue;
                    sb.AppendLine("=== " + tn + "." + m.Name);
                    var seen = new HashSet<string>();
                    for (int i = 0; i + 4 < il.Length; i++)
                    {
                        byte op = il[i];
                        if (op != 0x28 && op != 0x6F && op != 0x73) continue;
                        int tok = BitConverter.ToInt32(il, i + 1);
                        try
                        {
                            var mb = m.Module.ResolveMember(tok) as MethodBase;
                            if (mb == null) continue;
                            var dt = mb.DeclaringType;
                            if (dt == null) continue;
                            // 只记录自己程序集里的方法
                            if (dt.Assembly != asm) continue;
                            var key = dt.Name + "." + mb.Name;
                            if (seen.Add(key)) sb.AppendLine("   " + key);
                        }
                        catch { }
                    }
                }
            }
            File.WriteAllText("E:/my-projects/tools/psd2uiform_ilscan5.txt", sb.ToString(), Encoding.UTF8);
            Debug.Log("[IlScan5] lines=" + sb.ToString().Split('\n').Length);
        }
    }
}
