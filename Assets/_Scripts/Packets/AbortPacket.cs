using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Packets
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct AbortPacket
    {
        public PacketId Id;
        public int PlayerId;

        public AbortPacket(ref ArraySegment<byte> segment)
        {
            this = MemoryMarshal.Read<AbortPacket>(segment);

            segment = segment.Slice(PacketSize);
        }
        public static int PacketSize => Unsafe.SizeOf<AbortPacket>();
    }
}
