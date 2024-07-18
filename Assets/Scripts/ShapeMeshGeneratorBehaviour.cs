using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public sealed class ShapeMeshGeneratorBehaviour : MonoBehaviour
{
    [SerializeField]
    private bool _generateOnStart;

    [SerializeField]
    private bool _regenerateInUpdate;

    [SerializeField]
    private MeshFilter _meshFilter;

    [SerializeField]
    private MeshCollider _meshCollider;

    [SerializeField]
    private PlaneMeshGenerator _meshGenerator;

    [SerializeField]
    private ShapeScriptableObject _shapeScriptableObject;

    private Mesh _generatedMesh;

    private Material _dynamicMaterial;

    private IShape _shape;

    public IShape Shape
    {
        get => _shape;
        set => _shape = value;
    }

    private void Start()
    {
        if (_generateOnStart)
        {
            _shape = _shapeScriptableObject;

            GenerateAndApply();
        }
    }

    private void OnDestroy()
    {
        CleanupMesh();

        if (_dynamicMaterial != null)
        {
            Destroy(_dynamicMaterial);

            _dynamicMaterial = null;
        }
    }

    private void Update()
    {
        if (_regenerateInUpdate)
        {
            GenerateAndApply();
        }
    }

    public void GenerateAndApply()
    {
        CleanupMesh();

        if (_shape != null)
        {
            GenerateMeshFromShape();
        }
        else
        {
            _generatedMesh = _meshGenerator.Generate();
        }

        _meshFilter.sharedMesh = _generatedMesh;

        if (_meshCollider != null)
        {
            _meshCollider.sharedMesh = _generatedMesh;
        }
    }

    private void CleanupMesh()
    {
        if (_generatedMesh != null)
        {
            Destroy(_generatedMesh);

            _generatedMesh = null;
        }
    }

    private void GenerateMeshFromShape()
    {
        _meshGenerator.WorldSize = new Vector2(_shape.Width, _shape.Height);
        _meshGenerator.Resolution = new Vector2Int(_shape.Width, _shape.Height);

        if (_dynamicMaterial == null)
        {
            if (_meshFilter.TryGetComponent<MeshRenderer>(out var meshRenderer))
            {
                _dynamicMaterial = meshRenderer.material;
            }
        }

        if (_dynamicMaterial != null)
        {
            var textureScale = new Vector2(_shape.Width * 0.5f, _shape.Height * 0.5f);

            _dynamicMaterial.mainTextureScale = textureScale;

            if (GraphicsSettings.renderPipelineAsset is UniversalRenderPipelineAsset)
            {
                _dynamicMaterial.SetVector("_TextureScale", textureScale);
            }
        }

        _generatedMesh = _meshGenerator.GenerateFromShape(_shape);
    }
}
