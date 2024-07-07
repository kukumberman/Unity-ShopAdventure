using UnityEngine;

public sealed class BuildingObjectBehaviour : MonoBehaviour
{
    [SerializeField]
    private Vector2Int _pivot;

    public Vector2Int Pivot => _pivot;
}
