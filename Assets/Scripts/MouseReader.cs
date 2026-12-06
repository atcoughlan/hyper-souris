using UnityEngine;

public class MouseReader : MonoBehaviour
{
    public TextAsset miceAndObjectsJson;

    [System.Serializable]
    public class Json
    {
        public int mapId;
        public Mouse[] mice;
        public Object[] objects;
    }

    private bool initialized = false;
    [SerializeField] private MouseManager mouseManager;
    [SerializeField] private ObjectManager objectManager;
    
    void Start()
    {
        OnJsonReceived(miceAndObjectsJson.text);
    }

    public void OnJsonReceived(string json)
    {
        Json data = JsonUtility.FromJson<Json>(json);

        if (!initialized)
        {
            mouseManager.InitializeMice(data.mice);
            objectManager.InitializeObjects(data.objects);
            initialized = true;
        }
        else
        {
            mouseManager.UpdateMice(data.mice);
            objectManager.UpdateObjects(data.objects);
        }
    }
}
