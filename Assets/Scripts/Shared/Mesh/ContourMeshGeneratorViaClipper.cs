using System;
using System.Collections.Generic;
using UnityEngine;
using ClipperLib;

public sealed class ContourMeshGeneratorViaClipper
{
    private const float kMultiplier = 100;

    private readonly Vector3[] kOffsets = new Vector3[4]
    {
        new Vector3(-1, 0, 1),
        new Vector3(1, 0, 1),
        new Vector3(1, 0, -1),
        new Vector3(-1, 0, -1),
    };

    public Func<int, int, Vector3> FuncGridToWorld;

    public float CellSize;
    public float Offset;

    public List<List<Vector3>> GenerateOulines(IShape shape)
    {
        var paths = new List<List<List<IntPoint>>>();

        for (int y = 0; y < shape.Height; y++)
        {
            for (int x = 0; x < shape.Width; x++)
            {
                var solid = shape.CellAt(x, y);

                if (solid)
                {
                    var points = GenerateQuad(x, y);
                    paths.Add(new(0) { points });
                }
            }
        }

        var result = new List<List<IntPoint>>(0);

        Clipper cp = new Clipper();

        for (int i = 0; i < paths.Count; i++)
        {
            cp.Clear();
            cp.AddPaths(result, PolyType.ptSubject, true);
            cp.AddPaths(paths[i], PolyType.ptClip, true);

            var solution = new List<List<IntPoint>>();

            var executed = cp.Execute(
                ClipType.ctUnion,
                solution,
                PolyFillType.pftNonZero,
                PolyFillType.pftNonZero
            );

            if (!executed)
            {
                Debug.LogWarning("!executed");
                break;
            }

            result = solution;
        }

        var list = new List<List<Vector3>>(result.Count);

        for (int i = 0; i < result.Count; i++)
        {
            var path = result[i];

            var outline = new List<Vector3>(path.Count);

            for (var j = 0; j < path.Count; j++)
            {
                outline.Add(IntPointToVector3(path[j]));
            }

            list.Add(outline);
        }

        return list;
    }

    private List<IntPoint> GenerateQuad(int x, int y)
    {
        var list = new List<IntPoint>(4);

        var origin = FuncGridToWorld(x, y);

        var halfCellSize = CellSize * 0.5f;

        for (int i = 0; i < kOffsets.Length; i++)
        {
            var vec3 = origin + kOffsets[i] * halfCellSize + kOffsets[i] * Offset;

            list.Add(IntPointFromVector3(vec3));
        }

        return list;
    }

    private static IntPoint IntPointFromVector3(in Vector3 vec3)
    {
        return new IntPoint(vec3.x * kMultiplier, vec3.z * kMultiplier);
    }

    private static Vector3 IntPointToVector3(in IntPoint point)
    {
        return new Vector3(point.X / kMultiplier, 0, point.Y / kMultiplier);
    }
}
