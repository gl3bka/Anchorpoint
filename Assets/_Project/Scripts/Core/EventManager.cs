using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Anchorpoint.UI;
using UnityEngine;

namespace Anchorpoint.Events
{
    public sealed class EventManager : MonoBehaviour
    {
        [Header("Event list")]
        [SerializeField] private List<GameEvent> events = new();

        [Header("Timer settings")]
        [Min(0.1f)] [SerializeField] private float minDelaySeconds = 8f;
        [Min(0.1f)] [SerializeField] private float maxDelaySeconds = 15f;
        [SerializeField] private bool allowOverlappingEvents = true;

        [Header("Scene references")]
        [SerializeField] private Transform player;
        [SerializeField] private Transform baseCenter;
        [SerializeField] private PlayerLocationTracker locationTracker;
        [SerializeField] private NotificationQueue notifications;
        [SerializeField] private Transform eventRoot;
        [SerializeField] private LayerMask groundMask = ~0;

        private EventRuntimeContext _context;
        private int _activeEventsCount;

        private void Awake()
        {
            if (maxDelaySeconds < minDelaySeconds)
            {
                maxDelaySeconds = minDelaySeconds;
            }

            if (eventRoot == null)
            {
                eventRoot = transform;
            }

            _context = new EventRuntimeContext(
                player,
                baseCenter,
                locationTracker,
                notifications,
                this,
                eventRoot,
                groundMask);
        }

        private void Start()
        {
            StartCoroutine(EventLoop());
        }

        private IEnumerator EventLoop()
        {
            while (enabled)
            {
                float delay = Random.Range(minDelaySeconds, maxDelaySeconds);
                yield return new WaitForSeconds(delay);

                if (!allowOverlappingEvents && _activeEventsCount > 0)
                {
                    yield return new WaitUntil(() => _activeEventsCount == 0);
                }

                GameEvent nextEvent = PickRandomAvailableEvent();
                if (nextEvent == null)
                {
                    Debug.LogWarning("No available events for current player context.");
                    continue;
                }

                StartCoroutine(RunEvent(nextEvent));
            }
        }

        private GameEvent PickRandomAvailableEvent()
        {
            List<GameEvent> availableEvents = events
                .Where(eventAsset => eventAsset != null && eventAsset.CanRun(_context))
                .ToList();

            if (availableEvents.Count == 0)
            {
                return null;
            }

            float totalWeight = availableEvents.Sum(eventAsset => Mathf.Max(0.01f, eventAsset.Weight));
            float randomValue = Random.Range(0f, totalWeight);

            foreach (GameEvent eventAsset in availableEvents)
            {
                randomValue -= Mathf.Max(0.01f, eventAsset.Weight);
                if (randomValue <= 0f)
                {
                    return eventAsset;
                }
            }

            return availableEvents[^1];
        }

        private IEnumerator RunEvent(GameEvent gameEvent)
        {
            _activeEventsCount++;
            yield return gameEvent.Execute(_context);
            _activeEventsCount--;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            minDelaySeconds = Mathf.Max(0.1f, minDelaySeconds);
            maxDelaySeconds = Mathf.Max(minDelaySeconds, maxDelaySeconds);
        }
#endif
    }
}
