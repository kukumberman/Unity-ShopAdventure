using System.Collections.Generic;
using UnityEngine;

public sealed class UnityGifStorage : MonoBehaviour
{
    [SerializeField]
    private List<TextAsset> _binaryTextAssets;

    private List<GifScriptableObject> _runtimeGifs = new();

    public void Awake()
    {
        for (int i = 0; i < _binaryTextAssets.Count; i++)
        {
            var textAsset = _binaryTextAssets[i];

            var data = textAsset.bytes;
            var filename = textAsset.name;

            var gif = GifScriptableObject.DecodeUsing_UnityGifDecoder(data, filename);
            gif.name = filename;

            _runtimeGifs.Add(gif);
        }
    }

    private void OnDestroy()
    {
        for (int i = 0; i < _runtimeGifs.Count; i++)
        {
            var gif = _runtimeGifs[i];
            gif.Dispose();

            Destroy(gif);
        }

        _runtimeGifs.Clear();
    }

    public GifScriptableObject GetByName(string name)
    {
        return _runtimeGifs.Find(gif => gif.name == name);
    }
}
