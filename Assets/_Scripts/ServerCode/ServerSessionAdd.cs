using ClientCode;
using System;

namespace ServerCode
{
    partial class ServerSession
    {
        static void BroadCast(ArraySegment<byte> segment, int sourceId)
        {
            foreach (ServerSession session in globalSessions)
            {
                if (session == null || session.idx == sourceId)
                    continue;

                session.Send(segment);
            }
        }
    }
}
