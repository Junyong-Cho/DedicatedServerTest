using UnityEngine;

public static class AnimeStateHash
{
    public static readonly int IdleState = Animator.StringToHash("Artist1_Idle");
    public static readonly int WalkState = Animator.StringToHash("Artist1_Walk");
    public static readonly int AttackState = Animator.StringToHash("Artist1_Attack");
    public static readonly int DamageState = Animator.StringToHash("Artist1_Hurt");
}
