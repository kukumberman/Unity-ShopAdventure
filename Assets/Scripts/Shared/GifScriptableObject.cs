using System.Collections.Generic;
using UnityEngine;
using ThreeDISevenZeroR.UnityGifDecoder;

public sealed class GifScriptableObject : ScriptableObject
{
    public List<Texture2D> Textures = new();
    public List<Sprite> Sprites = new();
    public List<float> Delays = new();

    public void Dispose()
    {
        Delays.Clear();

        for (int i = 0; i < Sprites.Count; i++)
        {
            Destroy(Sprites[i]);
        }

        Sprites.Clear();

        for (int i = 0; i < Textures.Count; i++)
        {
            Destroy(Textures[i]);
        }

        Textures.Clear();
    }

    public static GifScriptableObject DecodeUsing_UnityGifDecoder(byte[] bytes, string filename)
    {
        var gif = CreateInstance<GifScriptableObject>();

        var gifStream = new GifStream(bytes);

        while (gifStream.HasMoreData)
        {
            switch (gifStream.CurrentToken)
            {
                case GifStream.Token.Image:
                    var image = gifStream.ReadImage();
                    var frame = new Texture2D(
                        gifStream.Header.width,
                        gifStream.Header.height,
                        TextureFormat.ARGB32,
                        false
                    );

                    frame.SetPixels32(image.colors);
                    frame.Apply();

                    gif.Textures.Add(frame);
                    gif.Delays.Add(image.SafeDelaySeconds * 1000); // More about SafeDelay below
                    break;

                case GifStream.Token.Comment:
                    var commentText = gifStream.ReadComment();
                    Debug.Log(commentText);
                    break;

                default:
                    gifStream.SkipToken(); // Other tokens
                    break;
            }
        }

        PopulateSprites(gif, filename);

        return gif;
    }

    public static GifScriptableObject DecodeUsing_mgGif(byte[] data, string filename)
    {
        var gif = CreateInstance<GifScriptableObject>();

        using var decoder = new MG.GIF.Decoder(data);

        MG.GIF.Image img = decoder.NextImage();

        while (img != null)
        {
            var texture = new Texture2D(img.Width, img.Height, TextureFormat.ARGB32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            texture.SetPixels32(img.RawImage);
            texture.Apply();

            gif.Textures.Add(texture);
            gif.Delays.Add(img.Delay);

            img = decoder.NextImage();
        }

        PopulateSprites(gif, filename);

        return gif;
    }

    private static void PopulateSprites(GifScriptableObject gif, string filename)
    {
        for (int i = 0; i < gif.Textures.Count; i++)
        {
            var texture = gif.Textures[i];
            texture.name = $"{filename}_Texture_{i}";

            var sprite = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f)
            );
            sprite.name = $"{filename}_Sprite_{i}";

            gif.Sprites.Add(sprite);
        }
    }
}
