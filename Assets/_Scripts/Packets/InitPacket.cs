using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Packets
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct InitPacket
    {
        public PacketId Id;
        public int PlayerId;

        public InitPacket (ref ArraySegment<byte> segment)
        {
            this = MemoryMarshal.Read<InitPacket>(segment);

            segment = segment.Slice(PacketSize);
        }
        public static int PacketSize => Unsafe.SizeOf<InitPacket>();
    }
}
