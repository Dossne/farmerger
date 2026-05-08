#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Farmerger.Editor
{
    public sealed class FarmergerItemSpritePostprocessor : AssetPostprocessor
    {
        private const string ItemFolder = "Assets/Resources/Farmerger/Items/";
        private const string UiFolder = "Assets/Resources/Farmerger/UI/";

        private void OnPreprocessTexture()
        {
            bool isItem = assetPath.StartsWith(ItemFolder);
            bool isUi = assetPath.StartsWith(UiFolder);
            if (!isItem && !isUi)
            {
                return;
            }

            TextureImporter importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
#endif
