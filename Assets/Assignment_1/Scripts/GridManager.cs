/*
 * © 2025 Abdul Hadhi Ubaythullah (Hades)
 * Created for the Unity Programming Test at Black March Studios.
 * This code is authored by Abdul Hadhi Ubaythullah and is not to be
 * reproduced or used outside the scope of this evaluation without permission.
 *
 * Contact: abdulhadhi.dev@gmail.com | https://abdulhadhi.netlify.app
 */

using UnityEngine;
public class GridManager : MonoBehaviour
{
    // decalre all the variables and properties needed for the grid manager
    public static GridManager Instance { get; private set; }
    public int Cubeonx = 10;
    public int Cubeony = 10;
    public GameObject Cube_1;
    public GameObject Cube_2;
    public ObstacleData obstacleData;
    public int gridWidth => Cubeonx; // change the name of the variable to gridWidth for esy under standing due to later assingment
    public int gridHeight => Cubeony;
    void Start()
    {
        GenerateGrid(); // Generate the grid at the start of the game
    }
    // logic for creating grid which is placing cubes in the grid
    void GenerateGrid()
    {
        for (int x = 0; x < Cubeonx; x++) // loop fro placing along x
        {
            for (int y = 0; y < Cubeony; y++) // loop for placing along y
            {
                bool isFirstCube = ((x + y) % 2 == 0);// alternate between two types of cubes
                GameObject prefabToUse = isFirstCube ? Cube_1 : Cube_2; // used terinary operator to choose the cube type
                string cubeTypeName = isFirstCube ? "Black" : "White"; // again used terinary operator to choose the cube type name

                GameObject cubeObj = Instantiate(prefabToUse, new Vector3(x, 0, y), Quaternion.identity);
                cubeObj.name = $"Cube {x},{y}"; // name the cube object with its grid position

                CubeInfo cube = cubeObj.GetComponent<CubeInfo>(); // get the CubeInfo component from the cube object to store the grid position and type

                int index = y * Cubeonx + x; // index 
                bool isObstacle = false;// obtacle
                if (obstacleData != null && index < obstacleData.obstacleMap.Length)// check if obstacle present
                {
                    isObstacle = obstacleData.obstacleMap[index];
                }

                cube.Init(x, y, cubeTypeName, isObstacle); //to initialize tile properties: grid coordinates, type name, and whether it’s an obstacle.
            }
        }
    }
    // change the grid to world scale
    public Vector3 GetWorldPosition(int x, int y)
    {
        return GridToWorld(new Vector2Int(x, y));
    }
    public Vector3 GetWorldPosition(Vector2Int gridPos)
    {
        return GridToWorld(gridPos);
    }
    public Vector2Int GetGridPosition(Vector3 worldPosition)
    {
        return WorldToGrid(worldPosition);
    }
    //check for oobatcle and the place is walkable or not
    public bool IsWalkable(Vector2Int gridPos)
    {
        if (!IsInsideGrid(gridPos.x, gridPos.y))
            return false;

        int index = gridPos.y * Cubeonx + gridPos.x;
        return obstacleData == null || !obstacleData.obstacleMap[index];
    }
    //check the coordiante fall on the correct
    public bool IsInsideGrid(int x, int y)
    {
        return x >= 0 && x < Cubeonx && y >= 0 && y < Cubeony;
    }
    // place og the grid later check in the enmy player placement
    public Vector3 GridToWorld(Vector2Int gridPos)
    {
        return new Vector3(gridPos.x, 0.5f, gridPos.y);
    }
    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        return new Vector2Int(Mathf.RoundToInt(worldPos.x), Mathf.RoundToInt(worldPos.z));
    }
}
