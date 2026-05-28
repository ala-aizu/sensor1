using UnityEngine;

public class HeartRateUpdate : MonoBehaviour
{
    public WebSocketClient webSocketClient;

    int heartRate = 0;
    Renderer cubeRenderer;

    void Start()
    {
        if (webSocketClient == null)
            webSocketClient = GameObject.FindWithTag("ws")?.GetComponent<WebSocketClient>();

        if (webSocketClient == null)
        {
            Debug.LogError("No WebSocketClient found! Tag your ws object with 'ws'.");
            return;
        }

        webSocketClient.OnHeartRateUpdate += OnNewHeartRate;
        cubeRenderer = GetComponent<Renderer>();
    }

    void OnNewHeartRate(int hr)
    {
        heartRate = hr;
    }

    void Update()
    {
        if (cubeRenderer == null) return;

        if (heartRate <= 0)
            cubeRenderer.material.color = Color.gray;
        else if (heartRate < 80)
            cubeRenderer.material.color = Color.green;
        else
            cubeRenderer.material.color = Color.red;
    }
}
