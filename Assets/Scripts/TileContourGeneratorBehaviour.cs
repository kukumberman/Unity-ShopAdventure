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

    [SerializeField]
    private Material _material;

    [SerializeField]
    private bool _combineMeshes;

    [SerializeField]
    private MeshFilter _combinedMeshFilter;

    private Dictionary<string, GameObject> _idToTilePrefab = new();

    private IShape _shape;

    private ShapeScriptableObject _shapeInflated;

    private string[] _strArray = new string[4];

    private List<KeyValuePair<string, Vector2Int>> _contourIds;

    private GameObject _contourContent;

    private Mesh _combinedMesh;

    private List<Vector3> _vertexBuffer;
    private List<int> _triangleBuffer;
    private List<Vector2> _uvBuffer;
    private List<Vector3> _normalBuffer;

    public void Create(IShape shape)
    {
        _shape = shape;

        CreateStorage();
        InflateShape();
        CreateContour();
    }

    private void CreateStorage()
    {
        if (_idToTilePrefab.Count > 0)
        {
            return;
        }

        for (int i = 0, length = _tileStorage.childCount; i < length; i++)
        {
            var child = _tileStorage.GetChild(i);

            _idToTilePrefab.Add(child.name, child.gameObject);
        }
    }

    private void InflateShape()
    {
        if (_shapeInflated == null)
        {
            _shapeInflated = ScriptableObject.CreateInstance<ShapeScriptableObject>();
        }

        IShape rawShape = _shapeInflated;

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
    }

    private void CreateContour()
    {
        _contourIds = new();

        for (int y = 0; y < _shapeInflated.Height - 1; y++)
        {
            for (int x = 0; x < _shapeInflated.Width - 1; x++)
            {
                var origin = new Vector2Int(x, y);

                var id = CreateIdAtPosition(origin);

                if (_idToTilePrefab.ContainsKey(id))
                {
                    var kvp = new KeyValuePair<string, Vector2Int>(id, origin);
                    _contourIds.Add(kvp);
                }
            }
        }

        if (_combineMeshes)
        {
            _vertexBuffer = new();
            _triangleBuffer = new();
            _uvBuffer = new();
            _normalBuffer = new();

            if (_combinedMesh != null)
            {
                Destroy(_combinedMesh);
            }

            _combinedMesh = CreateContourCombinedMesh();

            _combinedMesh.name = nameof(TileContourGeneratorBehaviour) + ".CombinedMesh";

            _combinedMeshFilter.sharedMesh = _combinedMesh;

            if (_combinedMeshFilter.TryGetComponent<MeshCollider>(out var meshCollider))
            {
                meshCollider.sharedMesh = _combinedMesh;
            }

            if (_combinedMeshFilter.TryGetComponent<MeshRenderer>(out var meshRenderer))
            {
                meshRenderer.sharedMaterial = _material;
            }
        }
        else
        {
            CreateContourPerObject();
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

        var meshRenderer = instance.GetComponentInChildren<MeshRenderer>();

        meshRenderer.sharedMaterial = _material;
    }

    private void CreateContourPerObject()
    {
        if (_contourContent != null)
        {
            Destroy(_contourContent);
        }

        _contourContent = new GameObject();
        _contourContent.transform.SetParent(transform);

        for (int i = 0; i < _contourIds.Count; i++)
        {
            var kvp = _contourIds[i];

            TryCreateObjectById(kvp.Key, kvp.Value);
        }
    }

    private Mesh CreateContourCombinedMesh()
    {
        for (int i = 0; i < _contourIds.Count; i++)
        {
            var kvp = _contourIds[i];
            AppendToBuffer(kvp.Key, kvp.Value);
        }

        var mesh = new Mesh();

        mesh.vertices = _vertexBuffer.ToArray();
        mesh.triangles = _triangleBuffer.ToArray();
        mesh.uv = _uvBuffer.ToArray();
        mesh.normals = _normalBuffer.ToArray();

        return mesh;
    }

    private void AppendToBuffer(string id, Vector2Int gridPosition)
    {
        var worldPosition = FuncGridToWorld(gridPosition);

        var prefab = _idToTilePrefab[id];
        var meshFilter = prefab.GetComponentInChildren<MeshFilter>();

        var matrix = meshFilter.transform.localToWorldMatrix;

        var originalMesh = meshFilter.mesh;

        var meshVertices = originalMesh.vertices;
        var meshTriangles = originalMesh.triangles;
        var meshUvs = originalMesh.uv;
        var meshNormals = originalMesh.normals;

        var triangleOffset = _vertexBuffer.Count;

        for (int j = 0; j < meshVertices.Length; j++)
        {
            var vertex = meshVertices[j];
            vertex = matrix.MultiplyVector(vertex);
            vertex += worldPosition;

            _vertexBuffer.Add(vertex);
        }

        for (int j = 0; j < meshTriangles.Length; j++)
        {
            _triangleBuffer.Add(triangleOffset + meshTriangles[j]);
        }

        for (int j = 0; j < meshNormals.Length; j++)
        {
            meshNormals[j] = matrix.MultiplyVector(meshNormals[j]);
        }

        _uvBuffer.AddRange(meshUvs);
        _normalBuffer.AddRange(meshNormals);
    }
}
