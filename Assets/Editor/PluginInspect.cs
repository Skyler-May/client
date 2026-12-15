// 反射 PSD2UIForm 插件的编辑器 API，输出到文件，方便脚本化调用
using System;
using System.Linq;
using System.Reflection;
using System.Text;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class PluginInspect
    {
        [MenuItem("NiuMa/Inspect PSD2UIForm Plugin")]
        public static void Dump()
        {
            var sb = new StringBuilder();
            var asms = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => a.GetName().Name.IndexOf("psd2ugui", StringComparison.OrdinalIgnoreCase) >= 0
                         || a.GetName().Name.IndexOf("psdreader", StringComparison.OrdinalIgnoreCase) >= 0)
                .ToArray();
            sb.AppendLine("assemblies=" + asms.Length);
            foreach (var asm in asms)
            {
                sb.AppendLine("ASM " + asm.FullName);
                Type[] types;
                try { types = asm.GetTypes(); }
                catch (ReflectionTypeLoadException ex)
                {
                    types = ex.Types.Where(t => t != null).ToArray();
                    sb.AppendLine("LOADER_EXCEPTIONS asm=" + asm.GetName().Name + " count=" + ex.LoaderExceptions.Length);
                    foreach (var le in ex.LoaderExceptions.Take(8))
                        sb.AppendLine("  LOADER " + (le == null ? "null" : le.Message));
                }
                foreach (var t in types.OrderBy(t => t.FullName))
                {
                    // 只关心 Editor 侧、可能有入口的类型
                    bool interesting = t.Namespace != null && (t.Namespace.StartsWith("cn.efunstudio") || t.Namespace.StartsWith("PSD")) ||
                        (true);
                    if (!interesting) continue;
                    sb.AppendLine("TYPE " + t.FullName + " (public=" + t.IsPublic + ")");
                    foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                    {
                        if (m.DeclaringType != t) continue;
                        bool menu = m.GetCustomAttributes(true).Any(a => a.GetType().Name == "MenuItem");
                        string ps = string.Join(", ", m.GetParameters().Select(p => p.ParameterType.Name + " " + p.Name));
                        string path = "";
if (menu)
{
    foreach (var a in m.GetCustomAttributes(true))
    {
        if (a.GetType().Name == "MenuItem")
        {
            var mi = a.GetType().GetProperty("menuItem");
            if (mi != null) path = " path=" + mi.GetValue(a);
        }
    }
}
sb.AppendLine("  METHOD " + (m.IsPublic ? "pub " : "nonpub ") + (m.IsStatic ? "static " : "") + m.Name + "(" + ps + ") -> " + m.ReturnType.Name + (menu ? "  [MenuItem]" + path : ""));
                    }
                    foreach (var p in t.GetProperties(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                        sb.AppendLine("  PROP " + p.PropertyType.Name + " " + p.Name + " (set=" + p.CanWrite + ")");
                    foreach (var f in t.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                        sb.AppendLine("  FIELD " + f.FieldType.Name + " " + f.Name);
                }
            }
            var outPath = "E:/my-projects/tools/psd2uiform_api.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));
            File.WriteAllText(outPath, sb.ToString(), Encoding.UTF8);
            Debug.Log("[PluginInspect] written " + outPath + " lines=" + sb.ToString().Split('\n').Length);
        }
    }
}
