using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class PlaneMeshGenerator
{
    public Vector2 WorldSize = new Vector2(1, 1);
    public Vector2 Pivot = new Vector2(0.5f, 0.5f);

    // "Value in range [1..255]. Unity can not handle greater than 65536 vertices per mesh"
    public Vector2Int Resolution = new Vector2Int(1, 1);

    public int Mode = 0;

    public Mesh Generate()
    {
        var mesh = new Mesh();

        var vertices = new List<Vector3>();
        var uvs = new List<Vector2>();
        var triangles = new List<int>();

        if (Mode == 0)
        {
            PlaneMeshMode0(vertices, uvs, triangles);
        }
        else if (Mode == 1)
        {
            PlaneMeshMode1(vertices, uvs, triangles);
        }
        else
        {
            throw new NotImplementedException();
        }

        mesh.vertices = vertices.ToArray();
        mesh.uv = uvs.ToArray();
        mesh.triangles = triangles.ToArray();

        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();

        return mesh;
    }

    private void PlaneMeshMode0(List<Vector3> vertices, List<Vector2> uvs, List<int> triangles)
    {
        var resolution = Resolution;
        var stepDistance = WorldSize / resolution;

        var offset2d = Vector2.Scale(WorldSize, Pivot);

        var height = resolution.y + 1;
        var width = resolution.x + 1;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var vertex = new Vector3(x * stepDistance.x, 0, y * stepDistance.y);
                vertex.x -= offset2d.x;
                vertex.z -= offset2d.y;
                vertices.Add(vertex);

                var xy = new Vector2(x, y);
                var uv = new Vector2(xy.x / resolution.x, xy.y / resolution.y);
                uvs.Add(uv);
            }
        }

        // Thanks to ChatGPT
        for (int y = 0; y < resolution.y; y++)
        {
            for (int x = 0; x < resolution.x; x++)
            {
                int startIndex = y * (resolution.x + 1) + x;

                triangles.Add(startIndex);
                triangles.Add(startIndex + resolution.x + 1);
                triangles.Add(startIndex + 1);

                triangles.Add(startIndex + resolution.x + 1);
                triangles.Add(startIndex + resolution.x + 2);
                triangles.Add(startIndex + 1);
            }
        }
    }

    private void PlaneMeshMode1(List<Vector3> vertices, List<Vector2> uvs, List<int> triangles)
    {
        var resolution = Resolution;
        var stepDistance = WorldSize / resolution;

        var width = resolution.x;
        var height = resolution.y;

        var gridPlacement = new GridPlacement();
        gridPlacement.GridSize = new Vector2Int(width, height);
        gridPlacement.Pivot = Pivot;
        gridPlacement.ChunkSize = stepDistance.x;
        gridPlacement.Spacing = 0;

        var cellSize = stepDistance.x;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var origin2d = gridPlacement.GetPosition(x, y);

                var bottomLeft = new Vector3(origin2d.x, 0, origin2d.y);
                bottomLeft.x -= cellSize * 0.5f;
                bottomLeft.z -= cellSize * 0.5f;

                var bottomRight = new Vector3(bottomLeft.x + cellSize, 0, bottomLeft.z);
                var topRight = new Vector3(bottomLeft.x + cellSize, 0, bottomLeft.z + cellSize);
                var topLeft = new Vector3(bottomLeft.x, 0, bottomLeft.z + cellSize);

                var startIndex = vertices.Count;

                vertices.Add(topLeft);
                vertices.Add(topRight);
                vertices.Add(bottomLeft);
                vertices.Add(bottomRight);

                uvs.Add(new Vector2(0, 1));
                uvs.Add(new Vector2(1, 1));
                uvs.Add(new Vector2(0, 0));
                uvs.Add(new Vector2(1, 0));

                triangles.Add(startIndex + 0);
                triangles.Add(startIndex + 1);
                triangles.Add(startIndex + 3);
                triangles.Add(startIndex + 0);
                triangles.Add(startIndex + 3);
                triangles.Add(startIndex + 2);
            }
        }
    }

    public Mesh GenerateFromShape(IShape shape)
    {
        var mesh = new Mesh();

        var resolution = Resolution;
        var stepDistance = WorldSize / resolution;

        var offset2d = Vector2.Scale(WorldSize, Pivot);

        var vertices = new List<Vector3>();
        var uvs = new List<Vector2>();

        var height = resolution.y + 1;
        var width = resolution.x + 1;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var gridY = (height - 1 - y);

                var vertex = new Vector3(x * stepDistance.x, 0, gridY * stepDistance.y);
                vertex.x -= offset2d.x;
                vertex.z -= offset2d.y;
                vertices.Add(vertex);

                var xy = new Vector2(x, y);
                var uv = new Vector2(xy.x / resolution.x, xy.y / resolution.y);
                uvs.Add(uv);
            }
        }

        var triangles = new List<int>();

        for (int y = 0; y < resolution.y; y++)
        {
            for (int x = 0; x < resolution.x; x++)
            {
                if (!shape.CellAt(x, y))
                {
                    continue;
                }

                int startIndex = y * (resolution.x + 1) + x;

                triangles.Add(startIndex);
                triangles.Add(startIndex + 1);
                triangles.Add(startIndex + resolution.x + 1);

                triangles.Add(startIndex + resolution.x + 1);
                triangles.Add(startIndex + 1);
                triangles.Add(startIndex + resolution.x + 2);
            }
        }

        mesh.vertices = vertices.ToArray();
        mesh.uv = uvs.ToArray();
        mesh.triangles = triangles.ToArray();

        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();

        return mesh;
    }
}
