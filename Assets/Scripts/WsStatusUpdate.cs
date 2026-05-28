using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class WsStatusUpdate : MonoBehaviour
{
    private WebSocketClient webSocketClient;
    private TextMeshProUGUI label;
    private 

    void Start()
    {
        label = GetComponent<TextMeshProUGUI>();
        webSocketClient = GameObject.FindWithTag("ws")?.GetComponent<WebSocketClient>();
    }

    void Update()
    {
        if (webSocketClient == null || label == null) return;

        label.text = $"{webSocketClient.serverUrl}\n{webSocketClient.Status}.\nLast HR:{webSocketClient.LatestHeartRate}"; 
    }
}
