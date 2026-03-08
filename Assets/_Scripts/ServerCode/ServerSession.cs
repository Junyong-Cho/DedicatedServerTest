using Packets;
using ServerCore.Buffers;
using ServerCore.Sessions;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using UnityEngine;

namespace ServerCode
{
    public class ServerSession : Session
    {
        static ServerSession[] globalSessions = new ServerSession[10000];
        static ConcurrentStack<int> sessionIdxManager = new(Enumerable.Range(0, 10000));

        EndPoint remote;

        int idx;

        protected override void OnConnect()
        {
            remote = _socket.RemoteEndPoint;

            Debug.Log($"{remote} connected");

            if(sessionIdxManager.TryPop(out int idx))
            {
                this.idx = idx;

                globalSessions[this.idx] = this;

                InitPacket packet = new()
                {
                    Id = PacketId.InitPacket,
                    PlayerId = this.idx
                };

                ArraySegment<byte> segment = SendBufferHandler.Open(InitPacket.PacketSize);

                MemoryMarshal.Write(segment, ref packet);

                segment = SendBufferHandler.Close(InitPacket.PacketSize);

                Send(segment);
            }
            else
            {
                this.idx = -1;
                Disconnect();
            }
        }

        protected override void OnDisconnect()
        {
            Debug.Log($"{remote} disconnected");

            if (idx >= 0)
            {
                sessionIdxManager.Push(idx);
                globalSessions[idx] = null;
            }

            SessionPool<ServerSession>.Return(this);
        }

        protected override int OnRecv(ArraySegment<byte> segment)
        {
            int processLen = 0;

            while (true)
            {
                if (segment.Count < 2)
                    return processLen;

                PacketId id = (PacketId)BitConverter.ToUInt16(segment);

                switch (id)
                {
                    case PacketId.MovePacket2D:
                        {
                            if (segment.Count < MovePacket2D.PacketSize)
                                return processLen;

                            MovePacket2D packet = new(ref segment);

                            processLen += MovePacket2D.PacketSize;

                            Debug.Log($"{packet.PlayerId}: ({packet.posX}, {packet.posY})");
                        }
                        break;
                }
            }
        }

        protected override void OnSend(int numOfBytes)
        {
            
        }
    }
}