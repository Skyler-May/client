// 通过反射调用 PSD2UIForm 插件的「生成预制体」菜单入口（headless 用）
using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class Psd2UIFormRunner
    {
        private const string PSD_PATH = "Assets/ArtSource/LandlordRoom/Room.psd";
        private const string EDITOR_PREFAB = "Assets/ArtSource/LandlordRoom/Room_UIFormEditor.prefab";

        public static void Run()
        {
            string target = Environment.GetCommandLineArgs().Any(a => a == "-psd2uiPrefab") ? EDITOR_PREFAB : PSD_PATH;
            var psd = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(target);
            if (psd == null)
            {
                Debug.LogError("[Psd2UI] 找不到资产: " + target);
                return;
            }
            Selection.activeObject = psd;
            Debug.Log("[Psd2UI] target=" + target + " selected " + psd.GetType().Name + " name=" + psd.name);

            var asm = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name.IndexOf("psd2ugui", StringComparison.OrdinalIgnoreCase) >= 0);
            if (asm == null) { Debug.LogError("[Psd2UI] 插件程序集未加载"); return; }

            var conv = asm.GetType("UGF.EditorTools.Psd2UGUI.Psd2UIFormConverter");
            if (conv == null) { Debug.LogError("[Psd2UI] 找不到 Psd2UIFormConverter"); return; }

            // 打印菜单路径（用 CustomAttributeData 读 menuItem 字段/属性）
            foreach (var m in conv.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (m.Name != "Psd2UIFormPrefabMenu" && m.Name != "ValidatePsd2UIFormPrefabMenu") continue;
                string path = "";
                foreach (var cad in m.GetCustomAttributesData())
                {
                    if (cad.AttributeType.Name == "MenuItem")
                    {
                        foreach (var na in cad.NamedArguments)
                            path += na.TypedValue.Value + " ";
                        if (cad.ConstructorArguments.Count > 0)
                            path += "ctor0=" + cad.ConstructorArguments[0].Value;
                    }
                }
                Debug.Log("[Psd2UI] menu " + m.Name + " -> " + path);
            }

            var validate = conv.GetMethod("ValidatePsd2UIFormPrefabMenu", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            object ok = null;
            try { ok = validate != null ? validate.Invoke(null, null) : null; }
            catch (Exception ex) { Debug.LogError("[Psd2UI] validate 抛异常: " + ex); }
            Debug.Log("[Psd2UI] validate=" + ok);

            var menu = conv.GetMethod("Psd2UIFormPrefabMenu", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            try
            {
                menu.Invoke(null, null);
                Debug.Log("[Psd2UI] menu 已调用");
            }
            catch (Exception ex)
            {
                Debug.LogError("[Psd2UI] 调用失败: " + ex);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
