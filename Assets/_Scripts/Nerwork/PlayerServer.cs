using Packets;
using ServerCode;
using ServerCore.Buffers;
using System;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;

public class PlayerServer : MonoBehaviour
{
    [SerializeField]
    Animator animator;

    [SerializeField]
    float speed = 3f;
    [SerializeField]
    int hp = 10;
    [SerializeField]
    GameObject fire;

    [SerializeField]
    TextMeshProUGUI IdText;

    public int playerId;

    Vector2 move;

    void Awake()
    {
#if UNITY_EDITOR
        fire.SetActive(false);
#else
        Destroy(this);
#endif
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Fire"))
        {
            DamagePacket packet = new()
            {
                Id = PacketId.DamagePacket,
                PlayerId = playerId
            };

            ArraySegment<byte> segment = SendBufferHandler.Open(DamagePacket.PacketSize);

            MemoryMarshal.Write(segment, ref packet);

            segment = SendBufferHandler.Close(DamagePacket.PacketSize);

            ServerSession.BroadCast(segment);

            Damaged();
        }    
    }

    void Update()
    {
        int state = animator.GetCurrentAnimatorStateInfo(0).shortNameHash;

        if (state == AnimeStateHash.AttackState || state == AnimeStateHash.DamageState)
            return;

        if (move != Vector2.zero)
            animator.Play(AnimeStateHash.WalkState);
        else
            animator.Play(AnimeStateHash.IdleState);

        if (move.x < 0)
        {
            transform.localScale = new(-1, 1);
        }
        else if (move.x > 0)
        {
            transform.localScale = new(1, 1);
        }

        transform.Translate(move * Time.deltaTime * speed);
    }

    public void SetPlayerId(int playerId)
    {
        IdText.text = playerId.ToString();
    }

    public void Attack()
    {
        int state = animator.GetCurrentAnimatorStateInfo(0).shortNameHash;

        if (state == AnimeStateHash.AttackState || state == AnimeStateHash.DamageState)
            return;

        animator.Play(AnimeStateHash.AttackState);
    }

    public void Shoot()
    {
        fire.SetActive(true);
    }

    public void ShootEnd()
    {
        fire.SetActive(false);
    }

    public void Damaged()
    {
        animator.Play(AnimeStateHash.DamageState);
    }

    public void Move(Vector2 move)
    {
        this.move = move;
    }
}