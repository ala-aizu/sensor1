using System;
using UnityEngine;
using NativeWebSocket;
using Newtonsoft.Json;

public class WebSocketClient : MonoBehaviour
{
    private WebSocket websocket;

    public string serverUrl = "ws://192.168.8.176:8082/heartrate2";
    public string Status = "unknown";
    public int LatestHeartRate = 0;

    public Action<int> OnHeartRateUpdate;

    [Serializable]
    public class Message
    {
        public DataMessage data;
    }

    [Serializable]
    public class DataMessage
    {
        public int[] hr;
        public string type;
    }

    async void Start()
    {
        Debug.Log("Connecting to " + serverUrl);
        websocket = new WebSocket(serverUrl);

        websocket.OnOpen += () => {
            Debug.Log("Connected!");
            Status = "connected";
        };

        websocket.OnError += (e) => {
            Debug.LogError("WebSocket error: " + e);
            Status = "error";
        };

        websocket.OnClose += (e) => {
            Debug.Log("Connection closed");
            Status = "closed";
        };

        websocket.OnMessage += (bytes) =>
        {
            string json = System.Text.Encoding.UTF8.GetString(bytes);
            Debug.Log("Received: " + json);

            try
            {
                Message msg = JsonConvert.DeserializeObject<Message>(json);
                
                if (msg?.data?.type == "heartrate2" && msg.data.hr.Length > 0)
                {
                    LatestHeartRate = msg.data.hr[0];
                    OnHeartRateUpdate?.Invoke(LatestHeartRate);
                }
            }
            catch (Exception e)
            {
                Debug.LogError("Bad JSON: " + e.Message);
            }
        };

        await websocket.Connect();
    }

    void Update()
    {
#if !UNITY_WEBGL || UNITY_EDITOR
        websocket?.DispatchMessageQueue();
#endif
    }

    async void OnApplicationQuit()
    {
        if (websocket != null)
            await websocket.Close();
    }
}
