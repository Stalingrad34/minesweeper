using System.IO;
using UnityEditor;
using UnityEngine;

public static class SpriteSaver
{
  public static void SaveSpriteAsPng(Sprite sprite, string assetPath)
  {
    Texture2D source = sprite.texture;

    Rect rect = sprite.textureRect;
    Texture2D cropped = new Texture2D(
      Mathf.RoundToInt(rect.width),
      Mathf.RoundToInt(rect.height),
      TextureFormat.RGBA32,
      false);

    Color[] pixels = source.GetPixels(
      Mathf.RoundToInt(rect.x),
      Mathf.RoundToInt(rect.y),
      Mathf.RoundToInt(rect.width),
      Mathf.RoundToInt(rect.height));

    cropped.SetPixels(pixels);
    cropped.Apply();

    File.WriteAllBytes(assetPath, cropped.EncodeToPNG());
    AssetDatabase.Refresh();
  }
}