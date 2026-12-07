using Assets.Scripts.Server;
using System.Collections.Concurrent;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseReader : MonoBehaviour
{

    public TextAsset miceAndObjectsJson;
    public TextAsset secondJsonForTest;

    [System.Serializable]
    public class Json
    {
        public int mapId;
        public Mouse[] mice;
        public Object[] objects;
    }

    public ConcurrentQueue<string> _tickQueue = new();

    private bool initialized = false;
    [SerializeField] private MouseManager mouseManager;
    [SerializeField] private ObjectManager objectManager;

    void Update()
    {
        // keeping just in case
        // if (Keyboard.current[Key.Space].wasPressedThisFrame)
        // {
        //     OnJsonReceived(secondJsonForTest.text);
        // }

        if (_tickQueue.TryDequeue(out string json))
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

    void Start()
    {
        // OnJsonReceived(miceAndObjectsJson.text);
    }

    public void OnJsonReceived(string json)
    {
        _tickQueue.Enqueue(json);
    }
}
