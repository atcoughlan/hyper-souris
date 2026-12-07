using System;
using UnityEngine;

public class MapService : MonoBehaviour
{
    [SerializeField] private HttpMiniClient client;
    [SerializeField] private string url = "http://127.0.0.1:5000/";

    public event Action<string> OnMapsFetched;

    void Start()
    {
        client.OnFetchCompleted += OnFetchCompleted;
    }

    private void OnDestroy()
    {
        client.OnFetchCompleted -= OnFetchCompleted;
    }

    public void FetchMaps()
    {
        Debug.Log("Map service start, fetching maps...");
        client.FetchData(url);
    }

    void OnFetchCompleted(string json)
    {
        Debug.Log($"Fetching maps completed : {json}");
        OnMapsFetched?.Invoke(json);
        // TODO: parse map :)
    }
}
