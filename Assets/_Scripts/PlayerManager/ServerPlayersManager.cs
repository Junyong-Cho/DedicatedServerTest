using Packets;
using ServerCode;
using ServerCore.Buffers;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using PlayerManager;

public class ServerPlayersManager : MonoBehaviour 
{ 
    [SerializeField]
    public PlayerServer prefab;

    static WaitForSeconds ping = new(0.05f);
    public static ServerPlayersManager Instance { get; private set; }
    Dictionary<int, PlayerServer> players = new();

    ConcurrentQueue<JobEvent> jobQueue = new();

    void Awake()
    {
#if UNITY_EDITOR
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        //Debug.Log("PlayerManager 생성");
#else
        Destroy(gameObject);
#endif
    }
    
    void Start()
    {
        StartCoroutine(SyncClient());
    }

    IEnumerator SyncClient()
    {
        while (true)
        {
            if (players.Count == 0)
            {
                yield return ping;
                continue;
            }

            int count = players.Count;
            int packetSize = MovePacket2D.PacketSize * count;

            ArraySegment<byte> segment = SendBufferHandler.Open(packetSize);

            int offset = 0;

            foreach (KeyValuePair<int, PlayerServer> pair in players)
            {
                MovePacket2D packet = new()
                {
                    Id = PacketId.MovePacket2D,
                    PlayerId = pair.Key,
                    Move = pair.Value.transform.position
                };

                MemoryMarshal.Write(segment.Slice(offset), ref packet);

                offset += MovePacket2D.PacketSize;
            }

            segment = SendBufferHandler.Close(packetSize);

            ServerSession.BroadCast(segment);

            yield return ping;
        }
    }

    void Update()
    {
        int process = 50;
        
        while (process-- > 0 && jobQueue.TryDequeue(out JobEvent job))
        {
            switch (job.JobType)
            {
                case JobType.Attack:
                    ApplyAttack(job.PlayerId);
                    break;
                case JobType.Destroy:
                    ApplyDestroy(job.PlayerId);
                    break;
                case JobType.Instant:
                    ApplyInstant(job.PlayerId);
                    break;
                case JobType.Move:
                    ApplyMove(job.PlayerId, job.Move);
                    break;
            }
        }
    }

    public void PushInstant(int playerId)
    {
        //Debug.Log($"{playerId} 생성");

        JobEvent job = new()
        {
            JobType = JobType.Instant,
            PlayerId = playerId
        };

        jobQueue.Enqueue(job);
    }

    public void PushMove(int playerId, Vector2 move)
    {
        //Debug.Log($"{playerId} move to ({move.x}, {move.y})");

        JobEvent job = new()
        {
            JobType = JobType.Move,
            PlayerId = playerId,
            Move = move
        };

        jobQueue.Enqueue(job);
    }

    public void PushAttack(int playerId)
    {
        //Debug.Log($"{playerId} Attack");

        JobEvent job = new()
        {
            JobType = JobType.Attack,
            PlayerId = playerId
        };

        jobQueue.Enqueue(job);
    }

    public void PushDestroy(int playerId)
    {
        //Debug.Log($"{playerId} Destroy");
        JobEvent job = new()
        {
            JobType = JobType.Destroy,
            PlayerId = playerId
        };

        jobQueue.Enqueue(job);
    }

    public void ApplyMove(int playerId, Vector2 move)
    {
        if (players.TryGetValue(playerId, out PlayerServer player))
        {
            player.Move(move);
        }
        else 
        {
            Debug.Log("존재하지 않는 id");
            return;
        }

    }

    public void ApplyInstant(int playerId)
    {
        Debug.Log("생성");
        if (players.ContainsKey(playerId))
        {
            Debug.Log("중복 id");
            return;
        }
        else
        {
            PlayerServer player = Instantiate(prefab, new Vector2(0, 0), Quaternion.identity);
            players[playerId] = player;
            player.playerId = playerId;
            player.SetPlayerId(playerId);
        }

    }

    public void ApplyAttack(int playerId)
    {
        if (players.TryGetValue(playerId, out PlayerServer player))
        {
            player.Attack();
        }
        else
        {
            Debug.Log("존재하지 않는 id");
            return;
        }

    }

    public void ApplyDestroy(int playerId)
    {
        if (players.Remove(playerId, out PlayerServer player))
        {
            Destroy(player.gameObject);
        }
    }
}