using System.Collections.Generic;
using UnityEngine;

// BFS di grid: cukup untuk peta 10x10-12x12, tanpa package tambahan.
// ponytail: BFS 4-arah (bukan A* berbobot); ganti ke A* kalau peta membesar.
public static class GridPath
{
    static readonly Vector2Int[] dirs =
    {
        new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1)
    };

    public static List<Vector3> Find(Vector3 from, Vector3 to)
    {
        var path = new List<Vector3>();
        var gm = GridManager.Instance;
        if (gm == null) { path.Add(to); return path; }

        int sx, sy, tx, ty;
        if (!gm.WorldToGrid(from, out sx, out sy) || !gm.WorldToGrid(to, out tx, out ty))
        {
            path.Add(to);
            return path;
        }

        var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        var queue = new Queue<Vector2Int>();
        var start = new Vector2Int(sx, sy);
        var goal = new Vector2Int(tx, ty);
        queue.Enqueue(start);

        bool found = false;
        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();
            if (cur == goal) { found = true; break; }

            for (int d = 0; d < dirs.Length; d++)
            {
                var next = cur + dirs[d];
                if (!gm.InBounds(next.x, next.y)) continue;
                if (gm.Blocked(next.x, next.y) && next != goal) continue;
                if (cameFrom.ContainsKey(next)) continue;
                cameFrom[next] = cur;
                queue.Enqueue(next);
            }
        }

        if (!found)
        {
            // jalur tertutup: jalan lurus saja, jangan biarkan NPC diam selamanya
            path.Add(to);
            return path;
        }

        var cells = new List<Vector2Int>();
        var c = goal;
        while (c != start)
        {
            cells.Add(c);
            c = cameFrom[c];
        }
        cells.Reverse();

        for (int i = 0; i < cells.Count; i++)
            path.Add(gm.CellCenter(cells[i].x, cells[i].y));

        path.Add(to);
        return path;
    }
}
