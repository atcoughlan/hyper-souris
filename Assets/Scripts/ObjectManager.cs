using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    public GameObject cheesePrefab;
    public GameObject cheeseContainer;
    public float cheeseDepth;

    private Dictionary<int, GameObject> objectInstances = new();

    public void InitializeObjects(Object[] objects)
    {
        int mazeWidth = 15;
        int mazeHeight = 15;

        int offsetX = mazeWidth / 2;
        int offsetY = mazeHeight / 2;

        foreach (Object obj in objects)
        {
            int x = obj.position.y;
            int y = obj.position.x;

            GameObject cheeseGameObject = Instantiate(cheesePrefab, new Vector3(x - offsetX, offsetY - y, cheeseDepth), Quaternion.identity);
            cheeseGameObject.transform.parent = cheeseContainer.transform;

            objectInstances.Add(obj.id, cheeseGameObject);
        }
    }

    public void UpdateObjects(Object[] objects)
    {
        // comme mice check id and if pu dedans, enleve le de la map
        HashSet<int> currentIds = objects.Select(obj => obj.id).ToHashSet();

        List<int> removedIds = objectInstances.Keys.Where(id => !currentIds.Contains(id)).ToList();

        foreach (int id in removedIds)
        {
            Destroy(objectInstances[id]);
            objectInstances.Remove(id);
        }
    }
}
