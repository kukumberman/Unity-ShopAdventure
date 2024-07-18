using UnityEngine;

public sealed class LevelPropVisualBehaviour : MonoBehaviour
{
    [SerializeField]
    private Transform _content;

    private int _currentIndex;

    private void Awake()
    {
        _currentIndex = Random.Range(0, _content.childCount);
    }

    [ContextMenu(nameof(ShowNext))]
    public void ShowNext()
    {
        _currentIndex = (_currentIndex + 1) % _content.childCount;

        for (int i = 0, length = _content.childCount; i < length; i++)
        {
            var child = _content.GetChild(i);

            var active = i == _currentIndex;

            child.gameObject.SetActive(active);
        }
    }
}
