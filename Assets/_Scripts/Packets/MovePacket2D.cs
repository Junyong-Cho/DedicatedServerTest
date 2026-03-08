using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Packets
{

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct MovePacket2D
    {
        public PacketId Id;
        public int PlayerId;
        public float posX;
        public float posY;

        public MovePacket2D(ref ArraySegment<byte> segment)
        {
            this = MemoryMarshal.Read<MovePacket2D>(segment);

            segment = segment.Slice(PacketSize);
        }
        public static int PacketSize => Unsafe.SizeOf<MovePacket2D>();
    }
}
