using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class HeartRateUpdate : MonoBehaviour
{
    private WebSocketClient webSocketClient;
    private Renderer cubeRenderer;

    void Start()
    {
        webSocketClient = GameObject.FindWithTag("ws")?.GetComponent<WebSocketClient>();
        cubeRenderer = GetComponent<Renderer>();

    }

    void Update()
    {
        if (webSocketClient.LatestHeartRate == 0) return;
        if (cubeRenderer == null) return;

        var heartRate = webSocketClient.LatestHeartRate;

        if (heartRate <= 0)
            cubeRenderer.material.color = Color.gray;
        else if (heartRate < 80)
            cubeRenderer.material.color = Color.green;
        else
            cubeRenderer.material.color = Color.red;
    }
}
