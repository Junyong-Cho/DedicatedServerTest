using System.Collections.Concurrent;
using System.Linq;
using System.Net;

namespace ServerCode
{
    partial class ServerSession
    {
        static ServerSession[] globalSessions = new ServerSession[100];
        static ConcurrentStack<int> sessionIdxManager = new(Enumerable.Range(0, 100));

        EndPoint remote;
        int idx;
    }
}
