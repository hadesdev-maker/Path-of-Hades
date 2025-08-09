/*
 * © 2025 Abdul Hadhi Ubaythullah (Hades)
 * Created for the Unity Programming Test at Black March Studios.
 * This code is authored by Abdul Hadhi Ubaythullah and is not to be
 * reproduced or used outside the scope of this evaluation without permission.
 *
 * Contact: abdulhadhi.dev@gmail.com | https://abdulhadhi.netlify.app
 */

using UnityEngine;
using TMPro;

public class TileHighlighter : MonoBehaviour
{
    public Camera cam;                     // Assign Main Camera in Inspector
    public TextMeshProUGUI CubeInfoText;  // Assign the UI Text component in Inspector
    public LayerMask cubeLayerMask;

    void Update()
    {
        if (Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, Mathf.Infinity, cubeLayerMask))
        {
            Debug.Log("Hit object: " + hit.collider.gameObject.name);
            CubeInfo cube = hit.collider.GetComponent<CubeInfo>();
            if (cube != null)
            {
                Debug.Log($"Cube info found at ({cube.x},{cube.y}), obstacle: {cube.isObstacle}");
                string obstacleText = cube.isObstacle ? "Obstacle: Yes" : "Obstacle: No";
                CubeInfoText.text = $"Cube: {cube.x}, {cube.y}\nType: {cube.cubeType}\n{obstacleText}";
            }
            else
            {
                CubeInfoText.text = "";
            }
        }
        else
        {
            CubeInfoText.text = "";
        }
    }
}

// the above are basic script for mouse track and raycast for displaying the values in the text compounds(grid, colour, obtacle check)
