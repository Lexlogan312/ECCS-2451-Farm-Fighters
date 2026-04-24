#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class SpriteConfigurationTool : EditorWindow
{
    [MenuItem("Tools/Configure All Sprites for Pixel Art")]
    static void ConfigureAllSprites()
    {
        string[] allTextures = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Gif/Super_Retro_Collection" });
        
        int count = 0;
        
        EditorUtility.DisplayProgressBar("Configuring Sprites", "Processing textures...", 0f);
        
        for (int i = 0; i < allTextures.Length; i++)
        {
            string guid = allTextures[i];
            string path = AssetDatabase.GUIDToAssetPath(guid);
            
            EditorUtility.DisplayProgressBar("Configuring Sprites", 
                $"Processing {i + 1}/{allTextures.Length}: {System.IO.Path.GetFileName(path)}", 
                (float)i / allTextures.Length);
            
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Multiple;
                importer.spritePixelsPerUnit = 16;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = 2048;
                
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                count++;
            }
        }
        
        EditorUtility.ClearProgressBar();
        Debug.Log($"✓ Configured {count} sprites for pixel art!");
        AssetDatabase.Refresh();
    }
}
#endif