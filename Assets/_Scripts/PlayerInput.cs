using Packets;
using ServerCore.Buffers;
using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [SerializeField]
    InputActionReference movement;
    [SerializeField]
    InputActionReference attack;

    void Awake()
    {
#if UNITY_EDITOR
        Destroy(gameObject);
#endif
        //if (Application.isBatchMode)
        //{
        //    Destroy(gameObject);
        //    return;
        //}
    }

    void OnEnable()
    {
        movement.action.performed += InputMoveStart;
        movement.action.canceled += InputMoveStart;
        attack.action.performed += InputAttack;
    }
    void OnDisable()
    {
        movement.action.performed -= InputMoveStart;
        movement.action.canceled -= InputMoveStart;
        attack.action.performed -= InputAttack;
    }

    void InputMoveStart(InputAction.CallbackContext context)
    {
        Move(context.ReadValue<Vector2>());
    }

    void InputMoveStop(InputAction.CallbackContext context)
    {
        Move(Vector2.zero);
    }

    void InputAttack(InputAction.CallbackContext context)
    {
        Attack();
    }

    void Move(Vector2 move)
    {
        if (NetworkManager.Instance.Session.PlayerId == -1)
            return;

        move.y = 0;
        move.Normalize();

        MovePacket2D packet = new()
        {
            Id = PacketId.MovePacket2D,
            PlayerId = NetworkManager.Instance.Session.PlayerId,
            Move = move
        };

        ArraySegment<byte> segment = SendBufferHandler.Open(MovePacket2D.PacketSize);

        MemoryMarshal.Write(segment, ref packet);

        segment = SendBufferHandler.Close(MovePacket2D.PacketSize);

        NetworkManager.Instance.Session.Send(segment);
    }
    void Attack()
    {
        if (NetworkManager.Instance.Session.PlayerId == -1)
            return;

        AttackPacket packet = new()
        {
            Id = PacketId.AttackPacket,
            PlayerId = NetworkManager.Instance.Session.PlayerId
        };

        ArraySegment<byte> segment = SendBufferHandler.Open(AttackPacket.PacketSize);

        MemoryMarshal.Write(segment, ref packet);

        segment = SendBufferHandler.Close(AttackPacket.PacketSize);

        NetworkManager.Instance.Session.Send(segment);
    }
}