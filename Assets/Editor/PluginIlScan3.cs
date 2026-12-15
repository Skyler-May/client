// 找出调用 jD2lxVptil(生成预制体) 的方法，并打印其签名与调用点附近的常量
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.IO;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class PluginIlScan3
    {
        public static void Run()
        {
            var asm = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name.IndexOf("psd2ugui", StringComparison.OrdinalIgnoreCase) >= 0);
            var sb = new StringBuilder();
            var targets = new HashSet<string> { "jD2lxVptil", "F0SLemGf5d", "B9hLyVA9AZ", "VUhFEAlmkZ", "UfwF5Ogs91", "GZtLxWWjxL" };
            foreach (var type in asm.GetTypes().Where(t => t.Namespace == "UGF.EditorTools.Psd2UGUI"))
            {
                foreach (var m in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    byte[] il;
                    try { il = m.GetMethodBody()?.GetILAsByteArray(); } catch { continue; }
                    if (il == null) continue;
                    var calls = new List<string>();
                    var strs = new List<string>();
                    for (int i = 0; i + 4 < il.Length; i++)
                    {
                        if (il[i] == 0x72)
                        {
                            int token = BitConverter.ToInt32(il, i + 1);
                            try { var s = m.Module.ResolveString(token); if (s != null) strs.Add(s); } catch { }
                        }
                        byte op = il[i];
                        if (op != 0x28 && op != 0x6F && op != 0x73) continue;
                        int tok = BitConverter.ToInt32(il, i + 1);
                        try
                        {
                            var mb = m.Module.ResolveMember(tok) as MethodBase;
                            if (mb != null && targets.Contains(mb.Name)) calls.Add(mb.Name);
                        }
                        catch { }
                    }
                    if (calls.Count > 0)
                    {
                        var ps = string.Join(", ", m.GetParameters().Select(p => p.ParameterType.Name + " " + p.Name));
                        sb.AppendLine("CALLER " + type.Name + "." + m.Name + "(" + ps + ")  calls: " + string.Join(",", calls.Distinct()));
                        if (strs.Count > 0) sb.AppendLine("   strings: " + string.Join(" | ", strs.Distinct().Select(s => s.Length > 40 ? s.Substring(0, 40) : s)));
                    }
                }
            }
            File.WriteAllText("E:/my-projects/tools/psd2uiform_ilscan3.txt", sb.ToString(), Encoding.UTF8);
            Debug.Log("[IlScan3] written lines=" + sb.ToString().Split('\n').Length);
        }
    }
}
