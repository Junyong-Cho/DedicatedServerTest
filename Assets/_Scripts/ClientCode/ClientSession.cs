using Packets;
using ServerCore.Sessions;
using System;
using UnityEngine;

namespace ClientCode
{
    public class ClientSession : Session
    {
        public int PlayerId { get; private set; } = -1;
        //public bool IsSending => _isSending;

        protected override void OnConnect()
        {
            Debug.Log($"서버 연결 {_socket.RemoteEndPoint}");
        }

        protected override void OnDisconnect()
        {
            NetworkManager.Instance.RequestShutdown();
        }

        protected override int OnRecv(ArraySegment<byte> segment)
        {
            int processLen = 0;

            while (segment.Count >= 2)
            {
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

                            Debug.Log($"Get PlayerId : {PlayerId}");
                        }
                        break;
                    case PacketId.MovePacket2D:
                        {
                            if (segment.Count < MovePacket2D.PacketSize)
                                return processLen;

                            MovePacket2D packet = new(ref segment);

                            processLen += MovePacket2D.PacketSize;

                            ClientPlayersManager.Instance.PushMove(packet.PlayerId, packet.Move);
                        }
                        break;
                    case PacketId.AttackPacket:
                        {
                            if (segment.Count < AttackPacket.PacketSize)
                                return processLen;

                            AttackPacket packet = new(ref segment);

                            processLen += AttackPacket.PacketSize;

                            ClientPlayersManager.Instance.PushAttack(packet.PlayerId);
                        }
                        break;
                    case PacketId.DamagePacket:
                        {
                            if (segment.Count < DamagePacket.PacketSize)
                                return processLen;

                            DamagePacket packet = new(ref segment);

                            processLen += DamagePacket.PacketSize;

                            ClientPlayersManager.Instance.PushDamage(packet.PlayerId);
                        }
                        break;
                    case PacketId.AbortPacket:
                        {
                            if (segment.Count < AbortPacket.PacketSize)
                                return processLen;

                            AbortPacket packet = new(ref segment);

                            processLen += AbortPacket.PacketSize;

                            ClientPlayersManager.Instance.PushDestroy(packet.PlayerId);
                        }
                        break;
                }
            }

            return processLen;
        }

        protected override void OnSend(int numOfBytes)
        {
        }
    }
}
