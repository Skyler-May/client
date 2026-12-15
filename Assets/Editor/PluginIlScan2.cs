// IL 扫描：找出插件里真正执行“生成预制体”的方法（调用 SaveAsPrefabAsset 的方法）
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.IO;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class PluginIlScan2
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
                        if (op != 0x28 && op != 0x6F && op != 0x73) continue; // call / callvirt / newobj
                        int token = BitConverter.ToInt32(il, i + 1);
                        try
                        {
                            var mb = m.Module.ResolveMember(token);
                            if (mb != null) calls.Add((mb.DeclaringType != null ? mb.DeclaringType.Name : "?") + "." + mb.Name);
                        }
                        catch { }
                    }
                    var hits = calls.Where(c => c.IndexOf("Prefab", StringComparison.OrdinalIgnoreCase) >= 0
                                             || c.IndexOf("ImportAsset", StringComparison.OrdinalIgnoreCase) >= 0
                                             || c.IndexOf("SaveAs", StringComparison.OrdinalIgnoreCase) >= 0).Distinct().ToArray();
                    if (hits.Length > 0)
                    {
                        var ps = string.Join(", ", m.GetParameters().Select(p => p.ParameterType.Name + " " + p.Name));
                        sb.AppendLine("M " + type.Name + "." + m.Name + "(" + ps + ")  ->  " + string.Join(" | ", hits.Take(8)));
                    }
                }
            }
            File.WriteAllText("E:/my-projects/tools/psd2uiform_ilscan2.txt", sb.ToString(), Encoding.UTF8);
            Debug.Log("[IlScan2] written lines=" + sb.ToString().Split('\n').Length);
        }
    }
}
