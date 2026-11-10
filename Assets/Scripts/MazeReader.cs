using UnityEngine;

public class MazeReader : MonoBehaviour
{
    public TextAsset mazeText;

    [System.Serializable]
    public class Maze
    {
        public int[] maze;
    }
    
    public Maze mazeObject = new();

    void Start()
    {
        mazeObject = JsonUtility.FromJson<Maze>(mazeText.text);
    }
}
