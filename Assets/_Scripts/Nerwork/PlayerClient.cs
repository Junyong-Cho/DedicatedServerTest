using TMPro;
using UnityEngine;

public class PlayerClient : MonoBehaviour
{
    [SerializeField]
    Animator animator;
    [SerializeField]
    GameObject fire;

    [SerializeField]
    float lerpSpeed = 15f;

    [SerializeField]
    TextMeshProUGUI IdText;

    Vector2 target;

    void Awake()
    {
#if UNITY_EDITOR
        Destroy(this);
#else
        fire.SetActive(false);
#endif
    }

    public void Move(Vector2 move)
    {
        target = move;
    }

    public void SetPlayerId(int playerId)
    {
        IdText.text = playerId.ToString();
    }

    public void Shoot()
    {
        fire.SetActive(true);
    }

    public void ShootEnd()
    {
        fire.SetActive(false);
    }

    public void Attack()
    {
        int state = animator.GetCurrentAnimatorStateInfo(0).shortNameHash;

        if (state == AnimeStateHash.AttackState || state == AnimeStateHash.DamageState)
            return;

        animator.Play(AnimeStateHash.AttackState);
    }

    public void Damage()
    {
        animator.Play(AnimeStateHash.DamageState);
    }

    void Update()
    {
        int state = animator.GetCurrentAnimatorStateInfo(0).shortNameHash;

        if (state == AnimeStateHash.AttackState || state == AnimeStateHash.DamageState)
            return;

        if (Vector2.Distance(transform.position, target) < 0.1f)
        {
            animator.Play(AnimeStateHash.IdleState);
        }
        else
        {
            animator.Play(AnimeStateHash.WalkState);

            if (transform.position.x < target.x)
            {
                transform.localScale = new(1, 1);
            }
            else if (transform.position.x > target.x)
            {
                transform.localScale = new(-1, 1);
            }
        }

        transform.position = Vector2.Lerp(transform.position, target, Time.deltaTime * lerpSpeed);
    }
}
