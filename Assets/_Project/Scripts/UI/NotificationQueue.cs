using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Anchorpoint.UI
{
    public sealed class NotificationQueue : MonoBehaviour
    {
        [Header("UI references")]
        [SerializeField] private Transform notificationParent;
        [SerializeField] private TextMeshProUGUI notificationPrefab;

        [Header("Queue settings")]
        [Min(1)] [SerializeField] private int maxNotifications = 3;
        [Min(0.1f)] [SerializeField] private float displayTimeSeconds = 3f;

        private readonly List<GameObject> _activeNotifications = new();

        public void Show(string message)
        {
            if (notificationParent == null || notificationPrefab == null)
            {
                Debug.LogWarning($"Notification skipped: {message}");
                return;
            }

            TextMeshProUGUI notification = Instantiate(notificationPrefab, notificationParent);
            notification.text = message;
            notification.gameObject.SetActive(true);
            notification.transform.SetSiblingIndex(0);

            _activeNotifications.Insert(0, notification.gameObject);

            while (_activeNotifications.Count > maxNotifications)
            {
                RemoveNotification(_activeNotifications[^1]);
            }

            StartCoroutine(RemoveAfterDelay(notification.gameObject));
        }

        private IEnumerator RemoveAfterDelay(GameObject notification)
        {
            yield return new WaitForSeconds(displayTimeSeconds);
            RemoveNotification(notification);
        }

        private void RemoveNotification(GameObject notification)
        {
            if (notification == null)
            {
                return;
            }

            _activeNotifications.Remove(notification);
            Destroy(notification);
        }
    }
}
