using Packets;
using UnityEngine;

public class OtherPlayer : MonoBehaviour
{
    [SerializeField]
    Animator animator;

    public void SetAnimator(int state)
    {
        
    }

    public void ApplySyncAnimation(MovePacket2D packet)
    {
        transform.position = new Vector3(packet.PosX, packet.PosY, 0);

        if (packet.State == AnimeState.Walk)
            animator.Play(AnimeStateHash.WalkState);
        else
            animator.Play(AnimeStateHash.IdleState);
    }
}