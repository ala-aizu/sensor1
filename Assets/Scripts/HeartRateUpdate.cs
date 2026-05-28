using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class HeartRateUpdate : MonoBehaviour
{
    private WebSocketClient webSocketClient;
    Renderer cubeRenderer;

    void Start()
    {
        webSocketClient = GameObject.FindWithTag("ws")?.GetComponent<WebSocketClient>();
        cubeRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        //TODO: change color of the cube based on HR value
    }
}
