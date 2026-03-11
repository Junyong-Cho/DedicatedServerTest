using Packets;
using ServerCore.Buffers;
using ServerCore.Sessions;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using UnityEditor;
using UnityEngine;

namespace ServerCode
{
    public partial class ServerSession : Session
    {
        static ServerSession[] globalSessions = new ServerSession[100];
        static ConcurrentStack<int> sessionIdxManager = new(Enumerable.Range(0, 100));

        public EndPoint Remote { get; private set; }
        int PlayerId;

        protected override void LogExceptionAndDisconnectAndRelease(object log)
        {
            Debug.Log(log);
            base.LogExceptionAndDisconnectAndRelease(log);
        }

        protected override void OnConnect()
        {
            Remote = _socket.RemoteEndPoint;

            Debug.Log($"{Remote} connected");

            if(sessionIdxManager.TryPop(out int idx))
            {
                PlayerId = idx;

                globalSessions[PlayerId] = this;

                if (SessionsManager.Instance.RegisterSession(this) == false)
                {
                    Disconnect();
                    return;
                }

                InitPacket packet = new()
                {
                    Id = PacketId.InitPacket,
                    PlayerId = PlayerId
                };

                ArraySegment<byte> segment = SendBufferHandler.Open(InitPacket.PacketSize);

                MemoryMarshal.Write(segment, ref packet);

                segment = SendBufferHandler.Close(InitPacket.PacketSize);

                Send(segment);

                ServerPlayersManager.Instance.PushInstant(PlayerId);
            }
            else
            {
                PlayerId = -1;
                Disconnect();
            }
        }

        protected override void OnDisconnect()
        {
            Debug.Log($"{Remote} disconnected");

            if (PlayerId == -1)
            {
                SessionPool<ServerSession>.Return(this);
                return;
            }

            SessionsManager.Instance.DisposeSession(this);

            ServerPlayersManager.Instance.PushDestroy(PlayerId);

            AbortPacket packet = new()
            {
                Id = PacketId.AbortPacket,
                PlayerId = PlayerId
            };

            ArraySegment<byte> segment = SendBufferHandler.Open(AbortPacket.PacketSize);

            MemoryMarshal.Write(segment, ref packet);

            segment = SendBufferHandler.Close(AbortPacket.PacketSize);

            BroadCast(segment);

            globalSessions[PlayerId] = null;
            sessionIdxManager.Push(PlayerId);
            SessionPool<ServerSession>.Return(this);
        }

        protected override int OnRecv(ArraySegment<byte> segment)
        {
            int processLen = 0;

            while (segment.Count >= 2)
            {
                PacketId id = (PacketId)BitConverter.ToUInt16(segment);

                switch (id)
                {
                    case PacketId.MovePacket2D:
                        {
                            if (segment.Count < MovePacket2D.PacketSize)
                                return processLen;

                            MovePacket2D packet = new(ref segment);

                            packet.Move.Normalize();

                            processLen += MovePacket2D.PacketSize;

                            //Debug.Log($"{packet.PlayerId} {packet.Move.x} {packet.Move.y}");

                            ServerPlayersManager.Instance.PushMove(packet.PlayerId, packet.Move);
                        }
                        break;
                    case PacketId.AttackPacket:
                        {
                            if (segment.Count < AttackPacket.PacketSize)
                                return processLen;

                            AttackPacket packet = new(ref segment);

                            processLen += AttackPacket.PacketSize;

                            //Debug.Log($"{packet.PlayerId} 공격");

                            ServerPlayersManager.Instance.PushAttack(packet.PlayerId);

                            ArraySegment<byte> sendSeg = SendBufferHandler.Open(AttackPacket.PacketSize);

                            MemoryMarshal.Write(sendSeg, ref packet);

                            sendSeg = SendBufferHandler.Close(AttackPacket.PacketSize);

                            BroadCast(sendSeg);
                        }
                        break;
                    default:
                        return -1;
                }
            }

            return processLen;
        }

        protected override void OnSend(int numOfBytes)
        {
            
        }

        public static void BroadCast(ArraySegment<byte> segment)
        {
            for (int i = 0; i < globalSessions.Length; i++)
            {
                if (globalSessions[i] == null)
                    continue;

                globalSessions[i].Send(segment);
            }
        }
    }
}