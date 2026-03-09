using Packets;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

    [SerializeField]
    OtherPlayer playerPrefabs;

    Dictionary<int, OtherPlayer> players = new();

    ConcurrentQueue<Action> jobQueue = new();
    
    void Awake()
    {
        Instance = this;
        Application.runInBackground = true;
    }

    void Update()
    {
        int process = 50;

        while (process-- > 0 && jobQueue.TryDequeue(out Action job))
            job?.Invoke();
    }

    public void PushMovePacket(MovePacket2D packet)
    {
        jobQueue.Enqueue(() => ApplyMove(packet));
    }

    public void PushDisconnectPlayer(int playerId)
    { 
        jobQueue.Enqueue(() => ApplyDisconnect(playerId));
    }

    void ApplyMove(MovePacket2D packet)
    {
        if(players.TryGetValue(packet.PlayerId, out OtherPlayer player) == false)
        {
            player = Instantiate(playerPrefabs);
            players[packet.PlayerId] = player;
        }
        player.ApplySyncAnimation(packet);
    }

    void ApplyDisconnect(int playerId)
    {
        if (players.Remove<int, OtherPlayer>(playerId, out OtherPlayer player))
            Destroy(player.gameObject);
    }
}
