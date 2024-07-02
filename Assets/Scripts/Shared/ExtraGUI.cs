using UnityEngine;

public static class ExtraGUI
{
    public static void DrawRect(Rect rect, Color color, float alpha = 0.5f)
    {
        var oldColor = GUI.color;

        color.a = alpha;

        GUI.color = color;
        GUI.Box(rect, "");

        GUI.color = oldColor;
    }
}
