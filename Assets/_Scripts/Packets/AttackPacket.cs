using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Packets
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct AttackPacket
    {
        public PacketId Id;
        public int PlayerId;

        public AttackPacket(ref ArraySegment<byte> segment)
        {
            this = MemoryMarshal.Read<AttackPacket>(segment);

            segment = segment.Slice(PacketSize);
        }

        public static int PacketSize => Unsafe.SizeOf<AttackPacket>();
    }
}
