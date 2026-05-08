#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

namespace Farmerger.Editor
{
    public static class FarmergerAndroidBranding
    {
        private const string PackageName = "com.dragonfarm.merger";
        private const string BrandingFolder = "Assets/Branding/Android";
        private const string SourceIconPath = BrandingFolder + "/farmerger_icon.png";
        private const string ForegroundIconPath = BrandingFolder + "/farmerger_icon_foreground.png";
        private const string BackgroundIconPath = BrandingFolder + "/farmerger_icon_background.png";
        private const int GeneratedIconSize = 1024;
        private const float AdaptiveForegroundScale = 0.72f;

        [MenuItem("Farmerger/Build/Apply Android Branding")]
        public static void ApplyAndroidBrandingMenu()
        {
            ApplyAndroidBranding();
        }

        public static void ApplyAndroidBranding()
        {
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(SourceIconPath) == null)
            {
                throw new FileNotFoundException($"Android icon source is missing at '{SourceIconPath}'.");
            }

            EnsureGeneratedIcons();

            Texture2D sourceIcon = LoadTexture(SourceIconPath);
            Texture2D foregroundIcon = LoadTexture(ForegroundIconPath);
            Texture2D backgroundIcon = LoadTexture(BackgroundIconPath);

            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageName);

#pragma warning disable CS0618
            AssignSingleLayerIcons(AndroidPlatformIconKind.Legacy, sourceIcon);
            AssignSingleLayerIcons(AndroidPlatformIconKind.Round, sourceIcon);
#pragma warning restore CS0618
            AssignAdaptiveIcons(backgroundIcon, foregroundIcon);

            AssetDatabase.SaveAssets();
            Debug.Log("Applied Android branding for Farmerger.");
        }

        private static void EnsureGeneratedIcons()
        {
            Texture2D sourceIcon = LoadTexture(SourceIconPath, readable: true, alphaIsTransparency: false);
            Color backgroundColor = SampleCornerAverage(sourceIcon);

            Texture2D backgroundIcon = CreateSolidTexture(GeneratedIconSize, backgroundColor);
            Texture2D foregroundIcon = CreateForegroundTexture(sourceIcon, GeneratedIconSize, AdaptiveForegroundScale);

            WriteTextureAsset(BackgroundIconPath, backgroundIcon);
            WriteTextureAsset(ForegroundIconPath, foregroundIcon);

            UnityEngine.Object.DestroyImmediate(backgroundIcon);
            UnityEngine.Object.DestroyImmediate(foregroundIcon);

            LoadTexture(BackgroundIconPath, readable: false, alphaIsTransparency: false);
            LoadTexture(ForegroundIconPath, readable: false, alphaIsTransparency: true);
        }

        private static void AssignSingleLayerIcons(PlatformIconKind kind, Texture2D texture)
        {
            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            if (icons == null || icons.Length == 0)
            {
                return;
            }

            foreach (PlatformIcon icon in icons)
            {
                icon.SetTexture(texture, 0);
            }

            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
        }

        private static void AssignAdaptiveIcons(Texture2D backgroundIcon, Texture2D foregroundIcon)
        {
            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive);
            if (icons == null || icons.Length == 0)
            {
                return;
            }

            foreach (PlatformIcon icon in icons)
            {
                Texture2D[] layers = new Texture2D[icon.maxLayerCount];
                if (layers.Length > 0)
                {
                    layers[0] = backgroundIcon;
                }

                if (layers.Length > 1)
                {
                    layers[1] = foregroundIcon;
                }

                for (int i = 2; i < layers.Length; i++)
                {
                    layers[i] = foregroundIcon;
                }

                icon.SetTextures(layers);
            }

            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive, icons);
        }

        private static Texture2D LoadTexture(string assetPath, bool readable = false, bool alphaIsTransparency = true)
        {
            ConfigureImporter(assetPath, readable, alphaIsTransparency);
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            if (texture == null)
            {
                throw new InvalidOperationException($"Failed to load texture at '{assetPath}'.");
            }

            return texture;
        }

        private static void ConfigureImporter(string assetPath, bool readable, bool alphaIsTransparency)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            }

            if (importer == null)
            {
                throw new InvalidOperationException($"Failed to access importer for '{assetPath}'.");
            }

            bool needsReimport =
                importer.textureType != TextureImporterType.Default ||
                importer.textureCompression != TextureImporterCompression.Uncompressed ||
                importer.mipmapEnabled ||
                importer.isReadable != readable ||
                importer.alphaIsTransparency != alphaIsTransparency ||
                importer.npotScale != TextureImporterNPOTScale.None;

            if (!needsReimport)
            {
                return;
            }

            importer.textureType = TextureImporterType.Default;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.isReadable = readable;
            importer.alphaIsTransparency = alphaIsTransparency;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();
        }

        private static Texture2D CreateSolidTexture(int size, Color color)
        {
            Texture2D texture = NewTexture(size);
            Color32[] pixels = new Color32[size * size];
            Color32 fill = color;
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = fill;
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }

        private static Texture2D CreateForegroundTexture(Texture2D source, int size, float scale)
        {
            Texture2D texture = NewTexture(size);
            Color32[] pixels = new Color32[size * size];
            float inset = (1f - scale) * 0.5f;

            for (int y = 0; y < size; y++)
            {
                float v = (y + 0.5f) / size;
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size;
                    int index = (y * size) + x;
                    if (u < inset || u > 1f - inset || v < inset || v > 1f - inset)
                    {
                        pixels[index] = new Color(0f, 0f, 0f, 0f);
                        continue;
                    }

                    float sourceU = Mathf.InverseLerp(inset, 1f - inset, u);
                    float sourceV = Mathf.InverseLerp(inset, 1f - inset, v);
                    Color sampled = source.GetPixelBilinear(sourceU, sourceV);
                    sampled.a = 1f;
                    pixels[index] = sampled;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }

        private static Texture2D NewTexture(int size)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            return texture;
        }

        private static Color SampleCornerAverage(Texture2D source)
        {
            int patch = Mathf.Clamp(source.width / 16, 8, 64);
            long totalR = 0;
            long totalG = 0;
            long totalB = 0;
            long samples = 0;

            AccumulatePatch(0, 0);
            AccumulatePatch(source.width - patch, 0);
            AccumulatePatch(0, source.height - patch);
            AccumulatePatch(source.width - patch, source.height - patch);

            if (samples == 0)
            {
                return new Color(0.15f, 0.2f, 0.27f, 1f);
            }

            return new Color(
                totalR / (255f * samples),
                totalG / (255f * samples),
                totalB / (255f * samples),
                1f);

            void AccumulatePatch(int startX, int startY)
            {
                int safeStartX = Mathf.Clamp(startX, 0, Mathf.Max(0, source.width - 1));
                int safeStartY = Mathf.Clamp(startY, 0, Mathf.Max(0, source.height - 1));
                int endX = Mathf.Min(source.width, safeStartX + patch);
                int endY = Mathf.Min(source.height, safeStartY + patch);
                for (int y = safeStartY; y < endY; y++)
                {
                    for (int x = safeStartX; x < endX; x++)
                    {
                        Color32 pixel = source.GetPixel(x, y);
                        totalR += pixel.r;
                        totalG += pixel.g;
                        totalB += pixel.b;
                        samples++;
                    }
                }
            }
        }

        private static void WriteTextureAsset(string assetPath, Texture2D texture)
        {
            string fullPath = Path.GetFullPath(assetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath) ?? BrandingFolder);
            File.WriteAllBytes(fullPath, texture.EncodeToPNG());
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
        }
    }
}
#endif
