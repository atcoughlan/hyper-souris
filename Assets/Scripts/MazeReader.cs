using Newtonsoft.Json;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MazeReader : MonoBehaviour
{
    public TextAsset mazeJson;
    public GameObject wallPrefab;
    public GameObject wallContainer;

    [SerializeField] private MapService mapService;

    private int mazeWidth;
    private int mazeHeight;
    public int mazeDepth = -2;
    
    public Maze mazeObject = new();

    void Start()
    {
        mapService.OnMapsFetched += ShowMap;
        mapService.FetchMaps();
    }

    void OnDestroy()
    {
        mapService.OnMapsFetched -= ShowMap; 
    }

    void ShowMap(string jsonMazes)
    {
        List<Maze> mazes = JsonConvert.DeserializeObject<List<Maze>>(jsonMazes);
        if (mazes == null || mazes.Count == 0)
        {
            Debug.LogWarning("mazes from map services are empty !");
            return;
        }

        mazeObject = mazes[0];

        mazeWidth = mazeObject.gridConfig.width;
        mazeHeight = mazeObject.gridConfig.height;
        
        int offsetX = mazeWidth / 2;
        int offsetY = mazeHeight / 2;

        for (int i = 0; i < mazeObject.tiles.Length; ++i)
        {
            int x = i % mazeWidth;
            int y = i / mazeWidth;

            if (mazeObject.tiles[i] == 1)
            {
                GameObject wallGameObject = Instantiate(wallPrefab, new Vector3(x - offsetX, offsetY - y, mazeDepth), Quaternion.identity);
                wallGameObject.transform.parent = wallContainer.transform;
            }
        }

        Camera camera = Camera.main;
        float aspectRatio = (float)Screen.width / Screen.height;
        float verticalSize = mazeHeight / 2f;
        float horizontalSize = mazeWidth / (2f * aspectRatio);

        camera.orthographicSize = Mathf.Max(verticalSize, horizontalSize) + 0.5f;
    }
}
