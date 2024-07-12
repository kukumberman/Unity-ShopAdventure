using UnityEngine;

public static class ShapeUnityUtility
{
    public static void FillShapeFromSprite(Sprite sprite, IShape shape)
    {
        var rect = sprite.rect;

        var x = (int)rect.x;
        var y = (int)rect.y;
        var width = (int)rect.width;
        var height = (int)rect.height;

        var pixels = sprite.texture.GetPixels(x, y, width, height);

        shape.Resize(width, height);

        for (int i = 0; i < pixels.Length; i++)
        {
            var xx = i % width;
            var yy = i / width;

            yy = height - 1 - yy;

            var solid = pixels[i] == Color.white;
            shape.SetCellAt(xx, yy, solid);
        }
    }
}
