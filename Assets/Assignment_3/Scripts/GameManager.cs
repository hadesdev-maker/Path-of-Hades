/*
 * © 2025 Abdul Hadhi Ubaythullah (Hades)
 * Created for the Unity Programming Test at Black March Studios.
 * This code is authored by Abdul Hadhi Ubaythullah and is not to be
 * reproduced or used outside the scope of this evaluation without permission.
 *
 * Contact: abdulhadhi.dev@gmail.com | https://abdulhadhi.netlify.app
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // declare ,call assing all the compounds 
    public GridManager gridManager;
    public ObstacleData obstacleData;
    public Camera mainCamera;
    public UnitController playerPrefab;
    public Bats enemyPrefab;
    private UnitController playerUnit;
    private Bats enemyUnit;

    private void Start() //to spawn the player and enmy prefab
    {
        playerUnit = CreateUnit(playerPrefab, new Vector2Int(5, 0));
        enemyUnit = CreateEnemy(enemyPrefab, new Vector2Int(8, 8), playerUnit, obstacleData);
    }

    private void Update()
    {
        // turns for each player & enmy (pc)
        if (TurnManager.Instance.currentTurn == TurnManager.Turn.Player)
        {
            HandlePlayerTurn();
        }
        else if (TurnManager.Instance.currentTurn == TurnManager.Turn.Enemy && !enemyUnit.IsMoving())
        {
            StartCoroutine(EnemyTurn());
        }
    }
    // for player movement click the player and click were to move it
    void HandlePlayerTurn()
    {
        if (Input.GetMouseButtonDown(0) && !playerUnit.IsMoving())
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Vector2Int targetPos = gridManager.GetGridPosition(hit.point);

                if (gridManager.IsWalkable(targetPos))
                {
                    List<Vector2Int> path = Pathfinding.FindPath(
                        playerUnit.GetGridPosition(),
                        targetPos,
                        gridManager,
                        obstacleData
                    );

                    if (path != null && path.Count > 0)
                    {
                        StartCoroutine(PlayerMoveAndEndTurn(path));
                    }
                }
            }
        }
    }
    // to move the player and end his turn
    IEnumerator PlayerMoveAndEndTurn(List<Vector2Int> path)
    {
        yield return StartCoroutine(playerUnit.MoveAlongPath(path));
        TurnManager.Instance.EndTurn();
    }
    // enemy turn
    IEnumerator EnemyTurn()
    {
        enemyUnit.TakeTurn(playerUnit.transform.position);
        while (enemyUnit.IsMoving())
        {
            yield return null;
        }
        TurnManager.Instance.EndTurn();
    }
    // crete playerunit
    UnitController CreateUnit(UnitController prefab, Vector2Int pos)
    {
        UnitController newUnit = Instantiate(prefab);
        newUnit.Init(gridManager, pos);
        return newUnit;
    }
    // create enemy units
    Bats CreateEnemy(Bats prefab, Vector2Int pos, UnitController player, ObstacleData obstacleData)
    {
        Bats newEnemy = Instantiate(prefab);
        newEnemy.InitAI(gridManager, pos, player, obstacleData);  // <-- pass obstacleData here
        return newEnemy;
    }

}
