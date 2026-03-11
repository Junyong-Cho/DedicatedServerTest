using UnityEngine;

namespace PlayerManager
{
    public struct JobEvent
    {
        internal JobType JobType;
        internal int PlayerId;
        internal Vector2 Move;
    }
}
