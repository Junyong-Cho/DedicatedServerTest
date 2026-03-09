using ServerCode;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

public class NetworkManager : MonoBehaviour
{
    public static NetworkManager Instance;
    volatile bool _shutdown = false;

    void Awake()
    {
        if(Instance!=null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        string host = Dns.GetHostName();
        
        IPAddress ip = Dns.GetHostAddresses(host).First(addr =>
        addr.AddressFamily == AddressFamily.InterNetwork &&
        addr != IPAddress.Loopback);

        int port = 8080;

        IPEndPoint endPoint = new(ip, port);

        if (Application.isBatchMode)
        {
            ClientListener listener = new(endPoint);

            listener.Start();
        }
        else
        {

        }
    }

    void Update()
    {
        if (_shutdown == true)
        {
            Debug.Log("Server Shutdown");

            _shutdown = false;
            Shutdown();
            return;
        }
    }

    void Shutdown()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void RequestShutdown()
    {
        _shutdown = true;
    }
}
