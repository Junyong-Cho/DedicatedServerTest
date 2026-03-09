using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Packets
{
    public enum AnimeState : byte
    {
        Idle,
        Walk
    }


    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MovePacket2D
    {
        public PacketId Id;
        public int PlayerId;
        public float PosX;
        public float PosY;
        public AnimeState State;

        public MovePacket2D(ref ArraySegment<byte> segment)
        {
            this = MemoryMarshal.Read<MovePacket2D>(segment);

            segment = segment.Slice(PacketSize);
        }
        public static int PacketSize => Unsafe.SizeOf<MovePacket2D>();
    }
}
