/*
 * © 2025 Abdul Hadhi Ubaythullah (Hades)
 * Created for the Unity Programming Test at Black March Studios.
 * This code is authored by Abdul Hadhi Ubaythullah and is not to be
 * reproduced or used outside the scope of this evaluation without permission.
 *
 * Contact: abdulhadhi.dev@gmail.com | https://abdulhadhi.netlify.app
 */
//decide whos turn is this  
using UnityEngine;
public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }
    // who holds current turn 
    public enum Turn { Player, Enemy }
    public Turn currentTurn = Turn.Player;
    private void Awake()
    {
        //check if another turnmager exit and delete current to ensure single gobal contoller over turns
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    // end of the turn
    public void EndTurn()
    {
        currentTurn = (currentTurn == Turn.Player) ? Turn.Enemy : Turn.Player;
    }
}
