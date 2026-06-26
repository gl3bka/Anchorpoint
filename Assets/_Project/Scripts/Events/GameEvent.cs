using System.Collections;
using UnityEngine;

namespace Anchorpoint.Events
{
    public abstract class GameEvent : ScriptableObject
    {
        [Header("Base event settings")]
        [SerializeField] private string eventTitle = "New event";
        [SerializeField] private EventArea area = EventArea.World;
        [Min(0.01f)] [SerializeField] private float weight = 1f;
        [TextArea] [SerializeField] private string notificationText = "Event started";

        public string EventTitle => eventTitle;
        public EventArea Area => area;
        public float Weight => weight;

        public virtual bool CanRun(EventRuntimeContext context)
        {
            return area == EventArea.Base ? context.IsPlayerOnBase : !context.IsPlayerOnBase;
        }

        public IEnumerator Execute(EventRuntimeContext context)
        {
            if (context.Notifications != null && !string.IsNullOrWhiteSpace(notificationText))
            {
                context.Notifications.Show(notificationText);
            }

            yield return Run(context);
        }

        protected abstract IEnumerator Run(EventRuntimeContext context);
    }
}
