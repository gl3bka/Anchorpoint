using Anchorpoint.UI;
using UnityEngine;

namespace Anchorpoint.Events
{
    public sealed class EventRuntimeContext
    {
        public EventRuntimeContext(
            Transform player,
            Transform baseCenter,
            PlayerLocationTracker locationTracker,
            NotificationQueue notifications,
            MonoBehaviour coroutineHost,
            Transform eventRoot,
            LayerMask groundMask)
        {
            Player = player;
            BaseCenter = baseCenter;
            LocationTracker = locationTracker;
            Notifications = notifications;
            CoroutineHost = coroutineHost;
            EventRoot = eventRoot;
            GroundMask = groundMask;
        }

        public Transform Player { get; }
        public Transform BaseCenter { get; }
        public PlayerLocationTracker LocationTracker { get; }
        public NotificationQueue Notifications { get; }
        public MonoBehaviour CoroutineHost { get; }
        public Transform EventRoot { get; }
        public LayerMask GroundMask { get; }

        public bool IsPlayerOnBase => LocationTracker != null && LocationTracker.IsPlayerOnBase;
    }
}
