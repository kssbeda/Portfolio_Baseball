#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace PortfolioBaseball.Editor
{
    public static class AddressablesPortfolioConfigurator
    {
        [MenuItem("Portfolio Baseball/Configure Addressables Groups")]
        public static void Configure()
        {
            AddressableAssetSettings settings =
                AddressableAssetSettingsDefaultObject.Settings;

            if (settings == null)
            {
                Debug.LogError(
                    "Addressables Settings not found. Open Window > Asset Management > Addressables > Groups and create settings first.");
                return;
            }

            EnsureGroup(settings, "Baseball_Core");
            EnsureGroup(settings, "Baseball_Stadium");
            EnsureGroup(settings, "Baseball_Players");
            EnsureGroup(settings, "Baseball_UI");
            EnsureGroup(settings, "Baseball_Audio");

            AssetDatabase.SaveAssets();

            Debug.Log(
                "Portfolio Addressables groups are ready: Core, Stadium, Players, UI, Audio.");
        }

        private static void EnsureGroup(
            AddressableAssetSettings settings,
            string groupName)
        {
            if (settings.FindGroup(groupName) != null)
                return;

            settings.CreateGroup(
                groupName,
                false,
                false,
                false,
                null,
                typeof(UnityEditor.AddressableAssets.Settings.GroupSchemas.BundledAssetGroupSchema),
                typeof(UnityEditor.AddressableAssets.Settings.GroupSchemas.ContentUpdateGroupSchema));
        }
    }
}
#endif
