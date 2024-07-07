using UnityEngine;

public sealed class PlaneMeshGeneratorBehaviour : MonoBehaviour
{
    [SerializeField]
    private bool _generateOnStart;

    [SerializeField]
    private bool _regenerateInUpdate;

    [SerializeField]
    private MeshFilter _meshFilter;

    [SerializeField]
    private PlaneMeshGenerator _meshGenerator;

    private Mesh _generatedMesh;

    private void Start()
    {
        if (_generateOnStart)
        {
            GenerateAndApply();
        }
    }

    private void OnDestroy()
    {
        CleanupMesh();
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

        _generatedMesh = _meshGenerator.Generate();

        _meshFilter.sharedMesh = _generatedMesh;
    }

    private void CleanupMesh()
    {
        if (_generatedMesh != null)
        {
            Destroy(_generatedMesh);

            _generatedMesh = null;
        }
    }
}
