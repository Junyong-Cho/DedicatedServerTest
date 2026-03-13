using ClientCode;
using ServerCode;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

public class NetworkManager : MonoBehaviour
{
    public static NetworkManager Instance { get; private set; }
    volatile bool _shutdown = false;

    public ClientSession Session { get; private set; }
    ClientListener listener;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        string host = Dns.GetHostName();
        //string host = "LOQ_of_catch";

        IPAddress ip = Dns.GetHostAddresses(host).First(addr =>
        addr.AddressFamily == AddressFamily.InterNetwork &&
        addr != IPAddress.Loopback);

        int port = 8080;

        IPEndPoint endPoint = new(ip, port);

        //if (Application.isBatchMode)
        //{
        //    ClientListener listener = new(endPoint);

        //    listener.Start();
        //}
        //else
        //{
        //    Session = new();

        //    Socket socket = new(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

        //    socket.Connect(endPoint);

        //    Session.Start(socket);
        //}


#if UNITY_EDITOR
        listener = new(endPoint);
        listener.Start();
#else
        Session = new();
        Socket socket = new(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

        socket.Connect(endPoint);

        Session.Start(socket);
#endif
    }
    void Shutdown()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void OnApplicationQuit()
    {
#if UNITY_EDITOR
        listener.Quit("Server Down");
#endif
    }

    public void RequestShutdown()
    {
        _shutdown = true;
    }

    void OnDestroy()
    {
        Session?.Disconnect();
    }

    bool startUpdate = true;

    void Update()
    {
        if (startUpdate)
        {
            startUpdate = false;
        }
        if (_shutdown == true)
        {
            _shutdown = false;
            Shutdown();
            Destroy(gameObject);
            return;
        }
    }

}
