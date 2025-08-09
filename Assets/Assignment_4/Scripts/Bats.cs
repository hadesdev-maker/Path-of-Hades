/*
 * © 2025 Abdul Hadhi Ubaythullah (Hades)
 * Created for the Unity Programming Test at Black March Studios.
 * This code is authored by Abdul Hadhi Ubaythullah and is not to be
 * reproduced or used outside the scope of this evaluation without permission.
 *
 * Contact: abdulhadhi.dev@gmail.com | https://abdulhadhi.netlify.app
 */
using System.Collections.Generic;
using UnityEngine;
public class Bats : UnitController, Turns //inherits unitcontroller to move //Turns interface for turn mnager
{
    private UnitController targetPlayer;
    private ObstacleData obstacleData;

    //initate fro position and get the target and chck the way for obstacle from onsatcle data
    public void InitAI(GridManager grid, Vector2Int startPos, UnitController player, ObstacleData obstacleData)
    {
        Init(grid, startPos);
        targetPlayer = player;
        this.obstacleData = obstacleData;
    }
    //for the enmy to take turn and find cueewnt position of the player
    public void TakeTurn(Vector3 playerPosition)
    {
        Vector2Int playerPos = targetPlayer.GetGridPosition();

        if (IsAdjacentToPlayer(playerPos))
        {
            // Enemy is already next to player; do nothing this turn
            return;
        }

        Vector2Int targetTile = GetClosestAdjacentTile(playerPos);

        if (targetTile != Vector2Int.zero)
        {
            List<Vector2Int> path = Pathfinding.FindPath(GetGridPosition(), targetTile, gridManager, obstacleData);
            if (path != null && path.Count > 0)
            {
                StartCoroutine(MoveAlongPath(path));
            }
        }
    }
    //check one tile from player
    private bool IsAdjacentToPlayer(Vector2Int playerPos)
    {
        return Mathf.Abs(playerPos.x - GetGridPosition().x) + Mathf.Abs(playerPos.y - GetGridPosition().y) == 1;
    }
    //check the cubes playr up down left  and right for cube present obtacle and shorest
    private Vector2Int GetClosestAdjacentTile(Vector2Int playerPos)
    {
        Vector2Int[] adjacentTiles =
        {
            new Vector2Int(playerPos.x + 1, playerPos.y),
            new Vector2Int(playerPos.x - 1, playerPos.y),
            new Vector2Int(playerPos.x, playerPos.y + 1),
            new Vector2Int(playerPos.x, playerPos.y - 1)
        };

        Vector2Int bestTile = Vector2Int.zero;
        float shortestDistance = float.MaxValue;

        foreach (var tile in adjacentTiles)
        {
            if (!gridManager.IsInsideGrid(tile.x, tile.y)) continue;

            float dist = Vector2Int.Distance(GetGridPosition(), tile);
            if (dist < shortestDistance)
            {
                shortestDistance = dist;
                bestTile = tile;
            }
        }
        return bestTile;
    }
}
