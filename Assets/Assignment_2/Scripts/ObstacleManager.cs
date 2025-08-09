/*
 * © 2025 Abdul Hadhi Ubaythullah (Hades)
 * Created for the Unity Programming Test at Black March Studios.
 * This code is authored by Abdul Hadhi Ubaythullah and is not to be
 * reproduced or used outside the scope of this evaluation without permission.
 *
 * Contact: abdulhadhi.dev@gmail.com | https://abdulhadhi.netlify.app
 */

//simple script fro toggle buttons creation

using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    public ObstacleData obstacleData;
    public GameObject[] obstaclePrefabs; // Assign 3 prefabs for obtacle

    void Start()
    {
        GenerateObstacles();
    }

    void GenerateObstacles()
    {
        for (int i = 0; i < obstacleData.obstacleMap.Length; i++)
        {
            if (obstacleData.obstacleMap[i])
            {
                int x = i % 10;
                int y = i / 10;

                // randomize obtacle
                int randomIndex = Random.Range(0, obstaclePrefabs.Length);
                GameObject chosenPrefab = obstaclePrefabs[randomIndex];

                Instantiate(chosenPrefab, new Vector3(x, 0.5f, y), Quaternion.identity);
            }
        }
    }
}
