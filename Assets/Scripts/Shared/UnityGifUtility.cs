using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UnityGifUtility
{
    private static readonly Dictionary<float, WaitForSeconds> Waits = new();

    public static IEnumerator Play(
        GifScriptableObject gif,
        Action<Sprite> onFrame,
        Action onComplete
    )
    {
        EnsureDictionary(gif);

        for (int i = 0; i < gif.Sprites.Count; i++)
        {
            var sprite = gif.Sprites[i];
            var delay = gif.Delays[i];

            onFrame.Invoke(sprite);

            var wait = Waits[delay];

            yield return wait;
        }

        onComplete?.Invoke();
    }

    private static void EnsureDictionary(GifScriptableObject gif)
    {
        for (int i = 0; i < gif.Delays.Count; i++)
        {
            var delay = gif.Delays[i];

            if (Waits.ContainsKey(delay))
            {
                continue;
            }

            Waits.Add(delay, new WaitForSeconds(delay / 1000f));
        }
    }
}
