using UnityEditor;
using jp.unisakistudio.posingsystemeditor;

namespace jp.unisakistudio.kawaiisittingeditor
{
    [InitializeOnLoad]
    internal static class KawaiiSittingLocalization
    {
        internal const string CatalogPath = "Packages/jp.unisakistudio.kawaiisitting/Editor/Localization/translations.json";
        static KawaiiSittingLocalization() => PosingSystemLocalization.RegisterProductCatalog(CatalogPath);
    }
}
