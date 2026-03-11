using ServerCode;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using UnityEngine;

public class SessionsManager : MonoBehaviour
{
    public static SessionsManager Instance { get; private set; }
    Dictionary<EndPoint, ServerSession> sessions = new();

    void Awake()
    {
#if UNITY_EDITOR
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
#else
        Destroy(gameObject);
#endif
    }

    public bool RegisterSession(ServerSession session)
    {
        if (sessions.ContainsKey(session.Remote))
        {
            Debug.Log("Duplicated Remote Session");
            return false;
        }

        sessions[session.Remote] = session;
        return true;
    }

    void OnApplicationQuit()
    {
        Shutdown();    
    }

    public void DisposeSession(ServerSession session)
    {
        sessions.Remove(session.Remote);
    }

    void Shutdown()
    {
        var sessionList = sessions.Values.ToList();

        foreach(ServerSession session in sessionList)
        {
            session.Disconnect();
        }
    }
}
