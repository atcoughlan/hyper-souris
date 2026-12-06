using System.Collections.Generic;
using UnityEngine;

public class MouseManager : MonoBehaviour
{
    public GameObject mousePrefab;
    public GameObject mouseContainer;
    public float mouseDepth;

    private Dictionary<int, GridMovement> miceInstances = new();

    public void InitializeMice(Mouse[] mice)
    {
        int mazeWidth = 15;
        int mazeHeight = 15;

        int offsetX = mazeWidth / 2;
        int offsetY = mazeHeight / 2;

        foreach (Mouse mouse in mice)
        {
            int x = mouse.position.y;
            int y = mouse.position.x;

            GameObject mouseGameObject = Instantiate(mousePrefab, new Vector3(x - offsetX, offsetY - y, mouseDepth), Quaternion.identity);
            mouseGameObject.transform.parent = mouseContainer.transform;

            GridMovement movement = mouseGameObject.GetComponent<GridMovement>();

            miceInstances.Add(mouse.id, movement);
        }
    }

    public void UpdateMice(Mouse[] mice)
    {
        // try get value in dict and update position by calling its grid movement component
        // need to update grid movement to lerp to new position instead of using direction
        // if mouse in prefabs that doesnt have json id match, make it die
    }
}
