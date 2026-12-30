using UnityEditor;
using UnityEngine;

namespace GrandpaMod
{
    // Import settings for Grandpa's files: the model keeps its clips as legacy animations (they are played by
    // name from code), and the textures are shrunk and compressed so that the phone does not run out of memory.
    public class GrandpaImport : AssetPostprocessor
    {
        const string Folder = "Assets/Grandpa/Resources/Grandpa/";

        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(Folder))
            {
                return;
            }
            ModelImporter importer = (ModelImporter)assetImporter;
            importer.animationType = ModelImporterAnimationType.Legacy;
            importer.importAnimation = true;
            importer.importCameras = false;
            importer.importLights = false;
#if UNITY_2019_3_OR_NEWER
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
#else
            importer.importMaterials = false;
#endif
            importer.animationCompression = ModelImporterAnimationCompression.Optimal;
            importer.isReadable = false;
        }

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Folder))
            {
                return;
            }
            TextureImporter importer = (TextureImporter)assetImporter;
            bool body = assetPath.EndsWith("body.png");
            importer.maxTextureSize = body ? 1024 : 512;
            importer.mipmapEnabled = true;
            importer.isReadable = false;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.sRGBTexture = true;
            // the alpha of the body texture is a mask, not see-through
            importer.alphaSource = TextureImporterAlphaSource.None;
        }
    }
}
