using PlayerManager;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

public class ClientPlayersManager : MonoBehaviour
{
    public static ClientPlayersManager Instance { get; private set; }    

    [SerializeField]
    PlayerClient prefab;

    Dictionary<int, PlayerClient> players = new();

    ConcurrentQueue<JobEvent> jobQueue = new();

    void Awake()
    {
#if UNITY_EDITOR
        Destroy(gameObject);
        return;
#else
        if (Instance != null & Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
#endif
    }


    void Update()
    {
        int process = 50;
        
        while(process-->0 && jobQueue.TryDequeue(out JobEvent job))
        {
            switch (job.JobType)
            {
                case JobType.Attack:
                    ApplyAttack(job.PlayerId);
                    break;
                case JobType.Damage:
                    ApplyDamage(job.PlayerId);
                    break;
                case JobType.Destroy:
                    ApplyDestroy(job.PlayerId);
                    break;
                case JobType.Move:
                    ApplyMove(job.PlayerId, job.Move);
                    break;
            }
        }
    }

    public void PushMove(int playerId, Vector2 move)
    {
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
        JobEvent job = new()
        {
            JobType = JobType.Attack,
            PlayerId = playerId
        };

        jobQueue.Enqueue(job);
    }

    public void PushDamage(int playerId)
    {
        JobEvent job = new()
        {
            JobType = JobType.Damage,
            PlayerId = playerId
        };

        jobQueue.Enqueue(job);
    }

    public void PushDestroy(int playerId)
    {
        JobEvent job = new()
        {
            JobType = JobType.Destroy,
            PlayerId = playerId
        };

        jobQueue.Enqueue(job);
    }

    public void ApplyMove(int playerId, Vector2 move)
    {
        if (players.TryGetValue(playerId, out PlayerClient player))
        {
            player.Move(move);
        }
        else
        {
            player = Instantiate(prefab, move, Quaternion.identity);
            players[playerId] = player;
            player.SetPlayerId(playerId);
        }
    }

    public void ApplyAttack(int playerId)
    {
        if (players.TryGetValue(playerId, out PlayerClient player))
        {
            player.Attack();
        }
        else
        {
            Debug.Log("존재하지 않는 id");
        }
    }

    public void ApplyDamage(int playerId)
    {
        if (players.TryGetValue(playerId, out PlayerClient player))
        {
            player.Damage();
        }
        else
        {
            Debug.Log("존재하지 않는 id");
        }
    }

    public void ApplyDestroy(int playerId)
    {
        if (players.Remove(playerId, out PlayerClient player))
        {
            Destroy(player.gameObject);
        }
    }
}
