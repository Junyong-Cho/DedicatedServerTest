using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Packets
{
    public struct DamagePacket
    {
        public PacketId Id;
        public int PlayerId;
        public int Damage;

        public DamagePacket(ref ArraySegment<byte> segment)
        {
            this = MemoryMarshal.Read<DamagePacket>(segment);

            segment = segment.Slice(PacketSize);
        }

        public static int PacketSize => Unsafe.SizeOf<DamagePacket>();
    }
}
