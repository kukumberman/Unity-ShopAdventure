using UnityEngine;

public sealed class LevelVisualBehaviour : MonoBehaviour
{
    [SerializeField]
    private Material[] _materials;

    [SerializeField]
    private MeshRenderer _meshRenderer;

    private int _currentIndex;

    public int Count => _materials.Length;

    public int CurrentIndex => _currentIndex;

    public void SetCurrentIndex(int index)
    {
        var validIndex = index >= 0 && index < _materials.Length;

        if (!validIndex)
        {
            return;
        }

        _currentIndex = index;

        _meshRenderer.sharedMaterial = _materials[_currentIndex];
    }
}
