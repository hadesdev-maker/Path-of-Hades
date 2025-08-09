/*
 * © 2025 Abdul Hadhi Ubaythullah (Hades)
 * Created for the Unity Programming Test at Black March Studios.
 * This code is authored by Abdul Hadhi Ubaythullah and is not to be
 * reproduced or used outside the scope of this evaluation without permission.
 *
 * Contact: abdulhadhi.dev@gmail.com | https://abdulhadhi.netlify.app
 */

//this method implements a Breadth First Search(BFS) to find the shortest path on a grid,avoiding obstacles.
using System.Collections.Generic;
using UnityEngine;
public static class Pathfinding
{
    public static List<Vector2Int> FindPath(Vector2Int start, Vector2Int end, GridManager grid, ObstacleData obstacles)
    {
        Queue<Vector2Int> frontier = new Queue<Vector2Int>();
        frontier.Enqueue(start);

        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        cameFrom[start] = start;

        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        while (frontier.Count > 0)
        {
            Vector2Int current = frontier.Dequeue();

            if (current == end)
                break;

            foreach (var dir in directions)
            {
                Vector2Int next = current + dir;

                if (!grid.IsInsideGrid(next.x, next.y)) continue;
                if (obstacles.obstacleMap[next.y * grid.gridWidth + next.x]) continue;
                if (cameFrom.ContainsKey(next)) continue;

                frontier.Enqueue(next);
                cameFrom[next] = current;
            }
        }

        if (!cameFrom.ContainsKey(end)) return null;

        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int curr = end;
        while (curr != start)
        {
            path.Add(curr);
            curr = cameFrom[curr];
        }
        path.Reverse();
        return path;
    }
}
