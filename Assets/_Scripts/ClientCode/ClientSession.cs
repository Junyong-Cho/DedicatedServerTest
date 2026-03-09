using Packets;
using ServerCore.Sessions;
using System;
using UnityEngine;

namespace ClientCode
{
    class ClientSession : Session
    {
        public int PlayerId { get; private set; } = -1;
        public bool IsSending => _isSending;

        protected override void OnConnect()
        {
            Debug.Log($"서버 연결 {_socket.RemoteEndPoint}");
        }

        protected override void OnDisconnect()
        {
            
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
                    case PacketId.InitPacket:
                        {
                            if (segment.Count < InitPacket.PacketSize)
                                return processLen;
                            InitPacket packet = new(ref segment);

                            processLen += InitPacket.PacketSize;

                            PlayerId = packet.PlayerId;

                            //Debug.Log($"플레이어 Id {PlayerId}");
                        }
                        break;
                    case PacketId.MovePacket2D:
                        {
                            if (segment.Count < MovePacket2D.PacketSize)
                                return processLen;

                            MovePacket2D packet = new(ref segment);

                            processLen += MovePacket2D.PacketSize;

                            PlayerManager.Instance.PushMovePacket(packet);
                        }
                        break;
                    case PacketId.AbortPacket:
                        {
                            Debug.Log("Abort Other");
                            if (segment.Count < AbortPacket.PacketSize)
                                return processLen;

                            AbortPacket packet = new(ref segment);

                            processLen += AbortPacket.PacketSize;

                            PlayerManager.Instance.PushDisconnectPlayer(packet.PlayerId);

                            Debug.Log($"{packet.PlayerId}");
                        }
                        break;
                    default:
                        return -1;
                }
            }
        }

        protected override void OnSend(int numOfBytes)
        {
        }
    }
}
