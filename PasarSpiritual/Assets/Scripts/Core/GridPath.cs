using System.Collections.Generic;
using UnityEngine;

// Weighted A* di grid: jalan batu (cost 0.65) lebih diutamakan daripada rumput (cost 1.0)
public static class GridPath
{
    static readonly Vector2Int[] Dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

    public static List<Vector3> Find(Vector3 fromWorld, Vector3 toWorld)
    {
        var gm = GridManager.Instance;
        if (gm == null) return new List<Vector3> { toWorld };
        var start = gm.ClosestCell(fromWorld);
        var goal = gm.ClosestCell(toWorld);
        var cells = FindPath(start, goal);
        if (cells == null || cells.Count == 0) return new List<Vector3> { toWorld };
        var worldPath = new List<Vector3>(cells.Count);
        foreach (var c in cells) worldPath.Add(gm.CellCenter(c.x, c.y));
        return worldPath;
    }

    public static List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal)
    {
        var gm = GridManager.Instance;
        if (gm == null || !gm.InBounds(start.x, start.y) || !gm.InBounds(goal.x, goal.y)) return null;

        var open = new List<Vector2Int> { start };
        var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        var gScore = new Dictionary<Vector2Int, float> { [start] = 0f };
        var fScore = new Dictionary<Vector2Int, float> { [start] = Heuristic(start, goal) };
        var closed = new HashSet<Vector2Int>();

        while (open.Count > 0)
        {
            int bestIdx = 0;
            float bestF = fScore.TryGetValue(open[0], out var f0) ? f0 : float.MaxValue;
            for (int i = 1; i < open.Count; i++)
            {
                float fi = fScore.TryGetValue(open[i], out var val) ? val : float.MaxValue;
                if (fi < bestF) { bestF = fi; bestIdx = i; }
            }

            var cur = open[bestIdx];
            if (cur == goal)
            {
                var path = new List<Vector2Int>();
                for (var p = cur; p != start; p = cameFrom[p]) path.Add(p);
                path.Reverse();
                return path;
            }

            open.RemoveAt(bestIdx);
            closed.Add(cur);

            foreach (var d in Dirs)
            {
                var n = cur + d;
                if (!gm.InBounds(n.x, n.y) || closed.Contains(n)) continue;
                if (n != goal && gm.Blocked(n.x, n.y)) continue;

                float stepCost = gm.IsPath(n.x, n.y) ? 0.65f : 1.0f;
                float tentativeG = gScore[cur] + stepCost;

                if (!gScore.TryGetValue(n, out var oldG) || tentativeG < oldG)
                {
                    cameFrom[n] = cur;
                    gScore[n] = tentativeG;
                    fScore[n] = tentativeG + Heuristic(n, goal);
                    if (!open.Contains(n)) open.Add(n);
                }
            }
        }
        return null;
    }

    static float Heuristic(Vector2Int a, Vector2Int b)
    {
        return (Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y)) * 0.65f;
    }
}
