using Newtonsoft.Json;
using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MazeReader : MonoBehaviour
{
    public TextAsset mazeJson;
    public GameObject wallPrefab;
    public GameObject wallContainer;

    [SerializeField] private MapService mapService;
    
    [SerializeField] private TMP_Dropdown mapDropdown;
    [SerializeField] private GameObject mapSelectionPanel;

    [SerializeField] private PingClient pingClient;

    private int mazeWidth;
    private int mazeHeight;
    public int mazeDepth = -2;

    private List<Maze> mazes;

    public Maze mazeObject = new();

    void Start()
    {
        mapService.OnMapsFetched += ShowMapSelection;
        mapService.FetchMaps();

        mapSelectionPanel.SetActive(false);
    }

    void OnDestroy()
    {
        mapService.OnMapsFetched -= ShowMapSelection; 
    }

    void ShowMapSelection(string jsonMazes)
    {
        mazes = JsonConvert.DeserializeObject<List<Maze>>(jsonMazes);
        if (mazes == null || mazes.Count == 0)
        {
            Debug.LogWarning("mazes from map services are empty !");
            return;
        }

        mapDropdown.ClearOptions();
        List<string> mapIds = new();
        foreach (Maze maze in mazes)
        {
            mapIds.Add(maze.id.ToString());
        }
        mapDropdown.AddOptions(mapIds);
        mapSelectionPanel.SetActive(true);
    }

    public async void StartSelectedMap()
    {
        if (mazes == null || mazes.Count == 0)
        {
            Debug.LogWarning("mazes from map services are empty !");
            return;
        }

        int selectedIndex = mapDropdown.value;
        mazeObject = mazes[selectedIndex];

        mapSelectionPanel.SetActive(false);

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

        // Start simulation!!
        await pingClient.StartSimulation(mazeObject.id);
    }
}
