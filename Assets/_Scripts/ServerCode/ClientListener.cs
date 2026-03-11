using ServerCore.Sessions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace ServerCode
{
    class ClientListener
    {
        Socket listener;
        int _argsCount;
        bool _shutdown = false;

        public ClientListener(EndPoint endPoint)
        {
            listener = new(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            
            listener.Bind(endPoint);
        }

        public void Start(int argsCount = 10, int listenCount = 1000)
        {
            Debug.Log("Server Start");

            listener.Listen(listenCount);

            _argsCount = argsCount;

            while (argsCount-- > 0)
            {
                SocketAsyncEventArgs args = new();

                args.Completed += OnAccpComplete;

                RegisterAccp(args);
            }

            Debug.Log($"Register Listener {_argsCount} Complete");
        }

        void RegisterAccp(SocketAsyncEventArgs args)
        {
            while (_shutdown == false)
            {
                args.AcceptSocket = null;

                try
                {
                    bool pending = listener.AcceptAsync(args);

                    if (pending == true)
                        return;

                    OnAccpComplete(null, args);
                }
                catch(Exception e)
                {
                    Debug.Log(e);
                    NetworkManager.Instance.RequestShutdown();
                    return;
                }
            }
        }

        void OnAccpComplete(object sender, SocketAsyncEventArgs args)
        {
            if(args.SocketError == SocketError.Success)
            {
                ServerSession session = SessionPool<ServerSession>.Rent();

                session.Start(args.AcceptSocket);
            }

            if (sender == null)
                return;

            RegisterAccp(args);
        }

        public void Stop()
        {
            if (_shutdown == false)
            {
                _shutdown = true;
                listener.Close();
                listener.Dispose();
                listener = null;
            }
        }
    }
}
