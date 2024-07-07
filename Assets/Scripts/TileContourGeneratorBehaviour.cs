using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class TileContourGeneratorBehaviour : MonoBehaviour
{
    private const string kSolidKey = "1";
    private const string kEmptyKey = "0";

    private static readonly Vector2Int[] kOffsets = new Vector2Int[4]
    {
        new Vector2Int(0, 0),
        new Vector2Int(1, 0),
        new Vector2Int(0, 1),
        new Vector2Int(1, 1)
    };

    public Func<Vector2Int, Vector3> FuncGridToWorld;

    [SerializeField]
    private Transform _tileStorage;

    private Dictionary<string, GameObject> _idToTilePrefab = new();

    private IShape _shape;

    private ShapeScriptableObject _shapeInflated;

    private string[] _strArray = new string[4];

    private GameObject _contourContent;

    public void Create(IShape shape)
    {
        _shape = shape;

        CreateStorage();
        InflateShape();
        CreateContour();
    }

    private void CreateStorage()
    {
        for (int i = 0, length = _tileStorage.childCount; i < length; i++)
        {
            var child = _tileStorage.GetChild(i);

            _idToTilePrefab.Add(child.name, child.gameObject);
        }
    }

    private void InflateShape()
    {
        var rawShape = new RawShape();

        rawShape.Resize(_shape.Width + 2, _shape.Height + 2);

        for (int y = 1; y < rawShape.Height - 1; y++)
        {
            for (int x = 1; x < rawShape.Width - 1; x++)
            {
                var xx = x - 1;
                var yy = y - 1;

                var value = _shape.CellAt(xx, yy);

                rawShape.SetCellAt(x, y, value);
            }
        }

        _shapeInflated = ScriptableObject.CreateInstance<ShapeScriptableObject>();
        _shapeInflated.SetShape(rawShape);
    }

    private void CreateContour()
    {
        _contourContent = new GameObject();
        _contourContent.transform.SetParent(transform);

        for (int y = 0; y < _shapeInflated.Height - 1; y++)
        {
            for (int x = 0; x < _shapeInflated.Width - 1; x++)
            {
                var origin = new Vector2Int(x, y);

                var id = CreateIdAtPosition(origin);

                TryCreateObjectById(id, origin);
            }
        }
    }

    private string CreateIdAtPosition(Vector2Int origin)
    {
        for (int i = 0; i < kOffsets.Length; i++)
        {
            var gridPosition = origin + kOffsets[i];
            var solid = _shapeInflated.CellAt(gridPosition.x, gridPosition.y);
            _strArray[i] = solid ? kSolidKey : kEmptyKey;
        }

        var id = string.Join("", _strArray);

        return id;
    }

    private void TryCreateObjectById(string id, Vector2Int gridPosition)
    {
        if (!_idToTilePrefab.TryGetValue(id, out var prefab))
        {
            return;
        }

        var position = FuncGridToWorld(gridPosition);

        var instance = Instantiate(prefab, position, Quaternion.identity);
        instance.SetActive(true);

        instance.name = id;

        instance.transform.SetParent(_contourContent.transform);
    }
}
