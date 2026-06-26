using UnityEngine;

namespace Anchorpoint.Events
{
    [RequireComponent(typeof(Collider))]
    public sealed class BaseZone : MonoBehaviour
    {
        private void Reset()
        {
            Collider zoneCollider = GetComponent<Collider>();
            zoneCollider.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out PlayerLocationTracker tracker))
            {
                tracker.SetOnBase(true);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out PlayerLocationTracker tracker))
            {
                tracker.SetOnBase(false);
            }
        }
    }
}
