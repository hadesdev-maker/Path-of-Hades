/*
 * © 2025 Abdul Hadhi Ubaythullah (Hades)
 * Created for the Unity Programming Test at Black March Studios.
 * This code is authored by Abdul Hadhi Ubaythullah and is not to be
 * reproduced or used outside the scope of this evaluation without permission.
 *
 * Contact: abdulhadhi.dev@gmail.com | https://abdulhadhi.netlify.app
 */

//scriptable obj for  obstacle placement

using UnityEngine;

[CreateAssetMenu(fileName = "ObstacleData", menuName = "Grid/ObstacleData")]
public class ObstacleData : ScriptableObject
{
    public bool[] obstacleMap = new bool[100]; // 10x10 grid
}
