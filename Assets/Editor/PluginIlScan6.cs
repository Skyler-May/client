// 在整个插件程序集里找调用 jD2lxVptil(生成预制体) 的方法（含编译器生成的闭包类型）
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.IO;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class PluginIlScan6
    {
        public static void Run()
        {
            var asm = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name.IndexOf("psd2ugui", StringComparison.OrdinalIgnoreCase) >= 0);
            var sb = new StringBuilder();
            Type[] types;
            try { types = asm.GetTypes(); } catch (ReflectionTypeLoadException ex) { types = ex.Types.Where(t => t != null).ToArray(); }
            foreach (var type in types)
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
                            int t0 = BitConverter.ToInt32(il, i + 1);
                            try { var s = m.Module.ResolveString(t0); if (s != null && s.Length < 60) strs.Add(s); } catch { }
                        }
                        byte op = il[i];
                        if (op != 0x28 && op != 0x6F && op != 0x73) continue;
                        int tok = BitConverter.ToInt32(il, i + 1);
                        try
                        {
                            var mb = m.Module.ResolveMember(tok) as MethodBase;
                            if (mb != null && mb.Name == "jD2lxVptil") calls.Add(mb.DeclaringType.Name + "." + mb.Name);
                        }
                        catch { }
                    }
                    if (calls.Count > 0)
                    {
                        var ps = string.Join(", ", m.GetParameters().Select(p => p.ParameterType.Name + " " + p.Name));
                        sb.AppendLine("CALLER " + type.FullName + "." + m.Name + "(" + ps + ")");
                        if (strs.Count > 0) sb.AppendLine("   strings: " + string.Join(" | ", strs.Distinct().Take(8)));
                    }
                }
            }
            File.WriteAllText("E:/my-projects/tools/psd2uiform_ilscan6.txt", sb.ToString(), Encoding.UTF8);
            Debug.Log("[IlScan6] lines=" + sb.ToString().Split('\n').Length);
        }
    }
}
