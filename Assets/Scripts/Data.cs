
[System.Serializable]
public class Mouse
{
    public int id;
    public Position position;
    public State state;
    public AiAlgorithm aiAlgorithm;
    public ContextualState contextualState;
    public Orientation orientation;
}

[System.Serializable]
public class ContextualState
{
    public bool fight;
}

[System.Serializable]
public enum Orientation : int
{
    Up = 0,
    Right = 1,
    Down = 2,
    Left = 3
}

[System.Serializable]
public enum AiAlgorithm : int
{
    Random = 0,
    RightWall = 1
}

[System.Serializable]
public class Position
{
    public int x;
    public int y;
}

[System.Serializable]
public class State
{
    public bool alive;
    public int hunger;
    public int sanity;
}

[System.Serializable]
public class Object
{
    public int id;
    public Position position;
    public ObjectType objectType;
}

[System.Serializable]
public enum ObjectType : int
{
    cheese = 0
}

[System.Serializable]
public class Maze
{
    public int id;
    public string name;
    public GridConfig gridConfig;
    public int[] tiles;
}

[System.Serializable]
public class GridConfig
{
    public int width;
    public int height;
}