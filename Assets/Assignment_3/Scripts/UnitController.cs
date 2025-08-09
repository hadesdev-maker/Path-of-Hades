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
public class UnitController : MonoBehaviour
{
    protected GridManager gridManager;
    private Vector2Int gridPosition;
    private bool isMoving;
    public float moveSpeed = 3f;
    public Animator animator; 
    // inialite the all required things
    public void Init(GridManager gridManager, Vector2Int startPos)
    {
        this.gridManager = gridManager;
        this.gridPosition = startPos;
        transform.position = gridManager.GetWorldPosition(startPos.x, startPos.y);

        if (animator == null)
            animator = GetComponent<Animator>();
    }
    public Vector2Int GetGridPosition()
    {
        return gridPosition;
    }
    //for animation
    public bool IsMoving()
    {
        return isMoving;
    }
    // to make the unit move along the grid path smoothly and animations
    public IEnumerator MoveAlongPath(List<Vector2Int> path)
    {
        isMoving = true;
        animator.SetBool("isRunning", true);

        foreach (Vector2Int pos in path)
        {
            Vector3 targetPos = gridManager.GetWorldPosition(pos.x, pos.y);
            while (Vector3.Distance(transform.position, targetPos) > 0.05f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPos,
                    moveSpeed * Time.deltaTime
                );
                yield return null;
            }
            gridPosition = pos;
        }
        animator.SetBool("isRunning", false);
        isMoving = false;
    }
}
