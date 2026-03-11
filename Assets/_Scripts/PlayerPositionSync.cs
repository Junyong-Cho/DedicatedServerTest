//using ClientCode;
//using Packets;
//using ServerCore.Buffers;
//using System;
//using System.Collections;
//using System.Linq;
//using System.Net;
//using System.Net.Sockets;
//using System.Runtime.InteropServices;
//using UnityEngine;

//public class PlayerPositionSync : MonoBehaviour
//{
//    public static PlayerPositionSync Instance { get; private set; }
//    public int PlayerId { get; private set; }

//    [SerializeField]
//    Animator animator;

//    static WaitForSeconds ping = new(0.05f);

//    void Awake()
//    {
//        if (Application.isBatchMode || (Instance != null && Instance != this))
//        {
//            Destroy(gameObject);
//            return;
//        }

//        string host = Dns.GetHostName();

//        IPAddress ip = Dns.GetHostAddresses(host).First(addr =>
//        addr.AddressFamily == AddressFamily.InterNetwork &&
//        addr != IPAddress.Loopback);

//        int port = 8080;

//        IPEndPoint endPoint = new(ip, port);

//        Socket socket = new(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

//        socket.Connect(endPoint);

//        session = new();

//        session.Start(socket);

//        StartCoroutine(GetPlayerId());
//    }

//    void Update()
//    {
        
//    }

//    void OnDestroy()
//    {
//        session?.Disconnect();
//    }

//    IEnumerator GetPlayerId()
//    {
//        while (session.PlayerId == -1)
//            yield return ping;

//        PlayerId = session.PlayerId;
//        Debug.Log($"PlayerId {PlayerId}");

//        StartCoroutine(Syncronize());
//    }

//    IEnumerator Syncronize()
//    {
//        while (true)
//        {
//            MovePacket2D movePacket = new()
//            {
//                Id = PacketId.MovePacket2D,
//                PlayerId = PlayerId,
//                PosX = transform.position.x,
//                PosY = transform.position.y,
//            };

//            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

//            if (state.shortNameHash == AnimeStateHash.IdleState)
//                movePacket.State = AnimeState.Idle;
//            else if (state.shortNameHash == AnimeStateHash.WalkState)
//                movePacket.State = AnimeState.Walk;
//            else
//                movePacket.State = AnimeState.Idle;

//            ArraySegment<byte> segment = SendBufferHandler.Open(MovePacket2D.PacketSize);

//            MemoryMarshal.Write(segment, ref movePacket);

//            segment = SendBufferHandler.Close(MovePacket2D.PacketSize);
//            session.Send(segment);

//            yield return ping;
//        }
//    }
//}
