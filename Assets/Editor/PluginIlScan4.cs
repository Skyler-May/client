// IL 扫描：找出哪写方法在调用 Ai* 类（AI 识别包的导出/应用入口）
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.IO;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class PluginIlScan4
    {
        public static void Run()
        {
            var asm = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name.IndexOf("psd2ugui", StringComparison.OrdinalIgnoreCase) >= 0);
            var sb = new StringBuilder();
            foreach (var type in asm.GetTypes().Where(t => t.Namespace == "UGF.EditorTools.Psd2UGUI"))
            {
                foreach (var m in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    byte[] il;
                    try { il = m.GetMethodBody()?.GetILAsByteArray(); } catch { continue; }
                    if (il == null) continue;
                    var calls = new List<string>();
                    for (int i = 0; i + 4 < il.Length; i++)
                    {
                        byte op = il[i];
                        if (op != 0x28 && op != 0x6F && op != 0x73 && op != 0x7B) continue;
                        int tok = BitConverter.ToInt32(il, i + 1);
                        try
                        {
                            var mb = m.Module.ResolveMember(tok) as MethodBase;
                            if (mb != null)
                            {
                                var dt = mb.DeclaringType;
                                string tn = dt != null ? dt.Name : "";
                                if (tn.StartsWith("Ai") || tn.IndexOf("AiJob") >= 0 || tn.IndexOf("AiRecognition") >= 0 || tn.IndexOf("AiAnalysis") >= 0)
                                    calls.Add(tn + "." + mb.Name);
                            }
                        }
                        catch { }
                    }
                    if (calls.Count > 0)
                    {
                        var ps = string.Join(", ", m.GetParameters().Select(p => p.ParameterType.Name));
                        sb.AppendLine("CALLER " + type.Name + "." + m.Name + "(" + ps + ")  ->  " + string.Join(" | ", calls.Distinct().Take(6)));
                    }
                }
            }
            File.WriteAllText("E:/my-projects/tools/psd2uiform_ilscan4.txt", sb.ToString(), Encoding.UTF8);
            Debug.Log("[IlScan4] lines=" + sb.ToString().Split('\n').Length);
        }
    }
}
