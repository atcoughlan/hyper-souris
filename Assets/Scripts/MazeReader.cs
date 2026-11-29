using UnityEngine;

public class MazeReader : MonoBehaviour
{
    public TextAsset mazeText;
    public GameObject wallPrefab;
    public GameObject wallContainer;
    
    public int mazeWidth = 15;
    public int mazeHeight = 15;
    public int mazeDepth = -2;

    [System.Serializable]
    public class Maze
    {
        public int[] maze;
    }
    
    public Maze mazeObject = new();

    void Start()
    {
        mazeObject = JsonUtility.FromJson<Maze>(mazeText.text);

        int offsetX = mazeWidth / 2;
        int offsetY = mazeHeight / 2;

        for (int i = 0; i < mazeObject.maze.Length; ++i)
        {
            int x = i / mazeWidth;
            int y = i % mazeWidth;

            if (mazeObject.maze[i] == 0)
            {
                GameObject wallGameObject = Instantiate(wallPrefab, new Vector3(x - offsetX, y - offsetY, mazeDepth), Quaternion.identity);
                wallGameObject.transform.parent = wallContainer.transform;
            }
        }        
    }
}
