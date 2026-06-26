using System.Collections;
using Anchorpoint.Events;
using Anchorpoint.UI;
using UnityEngine;

namespace Anchorpoint.Gameplay
{
    public sealed class ResourcePickup : MonoBehaviour
    {
        [SerializeField] private float interactionDistance = 2.2f;

        private ResourcePickupMode _pickupMode;
        private Transform _player;
        private NotificationQueue _notifications;
        private string _collectedNotification;
        private bool _playerInside;
        private bool _collected;

        public void Init(
            ResourcePickupMode pickupMode,
            Transform player,
            NotificationQueue notifications,
            string collectedNotification,
            float lifeTimeSeconds)
        {
            _pickupMode = pickupMode;
            _player = player;
            _notifications = notifications;
            _collectedNotification = collectedNotification;
            PrepareCollider();

            if (lifeTimeSeconds > 0f)
            {
                StartCoroutine(DestroyAfter(lifeTimeSeconds));
            }
        }

        private void Update()
        {
            if (_collected || _pickupMode != ResourcePickupMode.PressE || _player == null)
            {
                return;
            }

            bool closeEnough = Vector3.Distance(transform.position, _player.position) <= interactionDistance;
            if ((closeEnough || _playerInside) && Input.GetKeyDown(KeyCode.E))
            {
                Collect();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            _playerInside = true;
            if (_pickupMode == ResourcePickupMode.AutoOnTrigger)
            {
                Collect();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (IsPlayer(other))
            {
                _playerInside = false;
            }
        }

        private void PrepareCollider()
        {
            Collider itemCollider = GetComponent<Collider>();
            if (itemCollider == null)
            {
                SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
                sphereCollider.radius = 0.8f;
                itemCollider = sphereCollider;
            }

            itemCollider.isTrigger = true;
        }

        private bool IsPlayer(Collider other)
        {
            return other.TryGetComponent<PlayerLocationTracker>(out _)
                   || other.GetComponentInParent<PlayerLocationTracker>() != null;
        }

        private void Collect()
        {
            if (_collected)
            {
                return;
            }

            _collected = true;
            if (_notifications != null && !string.IsNullOrWhiteSpace(_collectedNotification))
            {
                _notifications.Show(_collectedNotification);
            }

            Destroy(gameObject);
        }

        private IEnumerator DestroyAfter(float lifeTimeSeconds)
        {
            yield return new WaitForSeconds(lifeTimeSeconds);

            if (!_collected)
            {
                Destroy(gameObject);
            }
        }
    }
}
