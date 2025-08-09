/*
 * © 2025 Abdul Hadhi Ubaythullah (Hades)
 * Created for the Unity Programming Test at Black March Studios.
 * This code is authored by Abdul Hadhi Ubaythullah and is not to be
 * reproduced or used outside the scope of this evaluation without permission.
 *
 * Contact: abdulhadhi.dev@gmail.com | https://abdulhadhi.netlify.app
 */

using UnityEngine;
public class CubeInfo : MonoBehaviour
{
    public int x; //declare x and y axis or grid position 
    public int y;
    public string cubeType;//decare a string for storing colour of the cube
    public bool isObstacle = false;//decleare a bool for checking if the cube has an obstacle or not
    public void Init(int gridX, int gridY, string type, bool obstacle = false)
    {
        x = gridX; //assign the values to the declared variables
        y = gridY;
        cubeType = type; //color of the cube
        isObstacle = obstacle; //to show if the cube has an obstacle or not
    }
}
