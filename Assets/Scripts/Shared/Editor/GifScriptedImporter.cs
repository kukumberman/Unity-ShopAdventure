using System.IO;
using UnityEditor.AssetImporters;

[ScriptedImporter(0, "magic.gif")]
public sealed class GifScriptedImporter : ScriptedImporter
{
    public override void OnImportAsset(AssetImportContext ctx)
    {
        var filename = Path.GetFileNameWithoutExtension(ctx.assetPath);

        byte[] data = File.ReadAllBytes(ctx.assetPath);

        //var gif = GifScriptableObject.DecodeUsing_mgGif(data, filename);
        var gif = GifScriptableObject.DecodeUsing_UnityGifDecoder(data, filename);

        ctx.AddObjectToAsset("Main", gif);
        ctx.SetMainObject(gif);

        for (int i = 0; i < gif.Textures.Count; i++)
        {
            var identifier = $"{i}";
            ctx.AddObjectToAsset(identifier + ".texture", gif.Textures[i]);
            ctx.AddObjectToAsset(identifier + ".sprite", gif.Sprites[i]);
        }
    }
}
