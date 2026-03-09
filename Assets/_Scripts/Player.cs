using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    Animator animator;
    [SerializeField]
    InputActionReference movement;
    [SerializeField]
    float speed = 3;

    void Start()
    {
    }

    void Update()
    {
        Vector2 move = movement.action.ReadValue<Vector2>();

        move.y = 0;

        if (move.x < 0)
            transform.localScale = new(-1, 1);
        else if (move.x > 0)
            transform.localScale = new(1, 1);

        if (move == Vector2.zero)
            animator.Play(AnimeStateHash.IdleState);
        else
            animator.Play(AnimeStateHash.WalkState);

        transform.Translate(move * Time.deltaTime * speed);
    }
}
