using System;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using HarmonyLib;

namespace WKLocalizationDebugger
{
    public static class WKLocalizationLoaderWrapper
    {
        public const string PLUGIN_GUID =
            "mimimi-turret.wk-localization-loader";
        public const BindingFlags MEMBER_FLAGS = BindingFlags.Public
            | BindingFlags.Static
            | BindingFlags.FlattenHierarchy;
        public static Assembly PluginAssembly;

        public static bool TryGetAssembly(out Assembly assembly)
        {
            if (PluginAssembly != null)
            {
                assembly = PluginAssembly;
                return true;
            }
            if (
                Chainloader.PluginInfos.TryGetValue(
                    PLUGIN_GUID,
                    out PluginInfo pluginInfo
                )
            )
            {
                assembly = pluginInfo?.Instance?.GetType()?.Assembly;
                PluginAssembly = assembly;
                return assembly != null;
            }
            assembly = null;
            return false;
        }

        public static bool TryGetModuleClass(
            string moduleName,
            out Type moduleClass
        )
        {
            moduleClass = null;
            if (TryGetAssembly(out Assembly assembly))
            {
                moduleClass = assembly.GetType(
                    "WKLocalizationLoader.Modules." + moduleName,
                    throwOnError: false
                );
            }
            return moduleClass != null;
        }

        public static bool TryGetModuleClassField(
            string moduleName,
            string fieldName,
            out FieldInfo fieldInfo
        )
        {
            fieldInfo = null;
            if (TryGetModuleClass(moduleName, out Type moduleClass))
            {
                fieldInfo = moduleClass.GetField(fieldName, MEMBER_FLAGS);
            }
            return fieldInfo != null;
        }

        public static void EnableModule(string moduleName)
        {
            if (!TryGetModuleClass(moduleName, out Type moduleClass)) return;
            var isEnabledField = moduleClass
                .GetField("IsEnabled", MEMBER_FLAGS);
            if (isEnabledField?.FieldType == typeof(bool))
            {
                isEnabledField.SetValue(null, true);
                ApplyPatch(moduleClass);
            }
        }

        public static void ApplyPatch(Type moduleClass)
        {
            if (moduleClass is null) return;
            var isPatchedField = moduleClass
                .GetField("IsPatched", MEMBER_FLAGS);
            if (
                isPatchedField?.FieldType == typeof(bool)
                && !(bool)isPatchedField.GetValue(null)
            )
            {
                if (moduleClass.GetCustomAttribute<HarmonyPatch>() != null)
                {
                    var harmony = new Harmony(PLUGIN_GUID);
                    harmony.CreateClassProcessor(moduleClass).Patch();
                    isPatchedField.SetValue(null, true);
                }
                var patchScriptableObjectsMethod = moduleClass
                    .GetMethod("PatchScriptableObjects", MEMBER_FLAGS);
                if (patchScriptableObjectsMethod != null)
                {
                    patchScriptableObjectsMethod.Invoke(null, null);
                    isPatchedField.SetValue(null, true);
                }
            }
        }

        public static void DisableModule(string moduleName)
        {
            if (
                TryGetModuleClassField(
                    moduleName,
                    "IsEnabled",
                    out FieldInfo isEnabledField
                )
                && isEnabledField?.FieldType == typeof(bool)
            )
            {
                isEnabledField.SetValue(null, false);
            }
        }
    }
}

