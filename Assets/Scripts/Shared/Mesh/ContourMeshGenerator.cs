using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ContourMeshGenerator
{
    private struct Edge
    {
        public int IndexFrom;
        public int IndexTo;

        public Edge Opposite()
        {
            return Create(IndexTo, IndexFrom);
        }

        public static Edge Create(int indexFrom, int indexTo)
        {
            return new Edge { IndexFrom = indexFrom, IndexTo = indexTo };
        }
    }

    private struct Triangle
    {
        public int IndexA;
        public int IndexB;
        public int IndexC;

        public bool Contains(int index)
        {
            return index == IndexA || index == IndexB || index == IndexC;
        }
    }

    public List<Vector3> Vertices;
    public List<int> Triangles;

    private List<Edge> _edges = new();
    private List<Triangle> _triangles = new();

    private Dictionary<int, List<int>> _vertexIndexToNeighborsEdgeList = new();
    private Dictionary<int, List<int>> _vertexIndexToTriangleList = new();
    private Dictionary<int, int> _edgeIndexToTriangleCount = new();

    public List<List<Vector3>> ListOfOutlines = new();

    public string ToDebugString()
    {
        var sb = new StringBuilder();

        sb.AppendLine("Edges");

        for (int i = 0; i < _edges.Count; i++)
        {
            var edge = _edges[i];

            sb.AppendLine(
                string.Format(
                    "{0}: ({1}, {2}); Triangles: {3}; IsOutlineEdge: {4}",
                    i,
                    edge.IndexFrom,
                    edge.IndexTo,
                    _edgeIndexToTriangleCount[i],
                    IsOutlineEdge(i)
                )
            );
        }

        sb.AppendLine("Vertices");

        for (int i = 0; i < Vertices.Count; i++)
        {
            sb.AppendLine(
                string.Format(
                    "{0}: Edges: {1}; Triangles: {2}",
                    i,
                    _vertexIndexToNeighborsEdgeList[i].Count,
                    _vertexIndexToTriangleList[i].Count
                )
            );
        }

        return sb.ToString();
    }

    public void Prepare()
    {
        CreateCollections();

        var visited = new HashSet<int>();

        for (int i = 0; i < Vertices.Count; i++)
        {
            if (visited.Contains(i))
            {
                continue;
            }

            if (VertexIndexToOutline(i, out var indexedOutline))
            {
                var outline = ConvertOutline(indexedOutline);

                ListOfOutlines.Add(outline);

                for (int j = 0; j < indexedOutline.Count; j++)
                {
                    var vertexIndex = indexedOutline[j];
                    visited.Add(vertexIndex);
                }
            }
        }
    }

    public void CreateWallMeshData(
        float wallHeight,
        List<Vector3> vertices,
        List<int> triangles,
        List<Vector2> uvs
    )
    {
        for (int i = 0; i < ListOfOutlines.Count; i++)
        {
            WriteOutlineToBuffer(wallHeight, ListOfOutlines[i], vertices, triangles, uvs);
        }
    }

    private void AddEdge(Edge edge)
    {
        var oppositeEdge = edge.Opposite();

        if (!_edges.Contains(edge))
        {
            _edges.Add(edge);
        }

        if (!_edges.Contains(oppositeEdge))
        {
            _edges.Add(oppositeEdge);
        }
    }

    private bool IsOutlineEdge(int edgeIndex)
    {
        return _edgeIndexToTriangleCount[edgeIndex] == 1;
    }

    private void CreateCollections()
    {
        for (int i = 0; i < Triangles.Count; i += 3)
        {
            var a = Triangles[i + 0];
            var b = Triangles[i + 1];
            var c = Triangles[i + 2];

            AddEdge(Edge.Create(a, b));
            AddEdge(Edge.Create(b, c));
            AddEdge(Edge.Create(c, a));

            _triangles.Add(
                new Triangle
                {
                    IndexA = a,
                    IndexB = b,
                    IndexC = c
                }
            );
        }

        for (int i = 0; i < Vertices.Count; i++)
        {
            _vertexIndexToNeighborsEdgeList[i] = new List<int>();

            for (int j = 0; j < _edges.Count; j++)
            {
                var edge = _edges[j];

                if (edge.IndexFrom == i)
                {
                    _vertexIndexToNeighborsEdgeList[i].Add(j);
                }
            }

            _vertexIndexToTriangleList[i] = new List<int>();

            for (int j = 0; j < _triangles.Count; j++)
            {
                var triangle = _triangles[j];

                if (triangle.Contains(i))
                {
                    _vertexIndexToTriangleList[i].Add(j);
                }
            }
        }

        for (int i = 0; i < _edges.Count; i += 2)
        {
            _edgeIndexToTriangleCount[i] = 0;
            _edgeIndexToTriangleCount[i + 1] = 0;

            var edge = _edges[i];

            var listA = _vertexIndexToTriangleList[edge.IndexFrom];
            var listB = _vertexIndexToTriangleList[edge.IndexTo];

            var hashSet = new HashSet<int>(listA);
            hashSet.IntersectWith(listB);

            if (hashSet.Count == 1)
            {
                _edgeIndexToTriangleCount[i] = 1;
                _edgeIndexToTriangleCount[i + 1] = 1;
            }
            else
            {
                _edgeIndexToTriangleCount[i] += 2;
                _edgeIndexToTriangleCount[i + 1] += 2;
            }
        }
    }

    private bool VertexIndexToOutline(int vertexIndex, out List<int> outline)
    {
        outline = new();

        var queue = new Queue<int>();
        queue.Enqueue(vertexIndex);

        var visited = new HashSet<Edge>();

        while (queue.Count > 0)
        {
            var currentVertex = queue.Dequeue();

            var neighborEdges = _vertexIndexToNeighborsEdgeList[currentVertex];

            for (int j = 0; j < neighborEdges.Count; j++)
            {
                var edgeIndex = neighborEdges[j];

                var edge = _edges[edgeIndex];
                var connectedVertex = edge.IndexTo;

                if (visited.Contains(edge))
                {
                    continue;
                }

                visited.Add(edge);
                visited.Add(edge.Opposite());

                if (IsOutlineEdge(edgeIndex))
                {
                    outline.Add(currentVertex);

                    queue.Enqueue(connectedVertex);

                    break;
                }
            }
        }

        var valid = outline.Count > 0;

        if (valid)
        {
            outline.Add(vertexIndex);
        }

        return valid;
    }

    private List<Vector3> ConvertOutline(List<int> indexedOutline)
    {
        var outline = new List<Vector3>();

        for (int i = 0; i < indexedOutline.Count; i++)
        {
            var vertexIndex = indexedOutline[i];
            outline.Add(Vertices[vertexIndex]);
        }

        return outline;
    }

    private void WriteOutlineToBuffer(
        float wallHeight,
        List<Vector3> outline,
        List<Vector3> vertices,
        List<int> triangles,
        List<Vector2> uvs
    )
    {
        var heightOffset = Vector3.up * wallHeight;

        for (int i = 0; i < outline.Count - 1; i++)
        {
            var startIndex = vertices.Count;

            var topLeft = outline[i];
            var bottomLeft = outline[i] - heightOffset;

            var topRight = outline[i + 1];
            var bottomRight = outline[i + 1] - heightOffset;

            vertices.Add(topLeft);
            vertices.Add(topRight);
            vertices.Add(bottomRight);
            vertices.Add(bottomLeft);

            triangles.Add(startIndex + 0);
            triangles.Add(startIndex + 1);
            triangles.Add(startIndex + 2);

            triangles.Add(startIndex + 0);
            triangles.Add(startIndex + 2);
            triangles.Add(startIndex + 3);

            if (uvs == null)
            {
                continue;
            }

            uvs.Add(new Vector2(0, 1));
            uvs.Add(new Vector2(1, 1));
            uvs.Add(new Vector2(1, 0));
            uvs.Add(new Vector2(0, 0));
        }
    }
}
