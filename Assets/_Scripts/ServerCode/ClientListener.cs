using ServerCore.Listeners;
using System.Net;
using UnityEngine;

namespace ServerCode
{
    class ClientListener : SocketListener<ServerSession>
    {
        public ClientListener(EndPoint endPoint) : base(endPoint) { }

        protected override void OnRegister()
        {
            Debug.Log($"Register Listener {_argsCount} Complete");
        }

        protected override void OnStart()
        {
            Debug.Log("Server Start");
        }

        public override void Quit(object log)
        {
            if (_shutdown == false)
            {
                Debug.Log(log);
                _shutdown = true;
                _listener.Close();
                NetworkManager.Instance.RequestShutdown();
            }
        }
    }
}