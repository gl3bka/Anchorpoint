using System.Collections;
using System.Collections.Generic;
using Anchorpoint.Gameplay;
using UnityEngine;

namespace Anchorpoint.Events
{
    [CreateAssetMenu(menuName = "Anchorpoint Events/Resource Found", fileName = "ResourceFoundEvent")]
    public sealed class ResourceFoundEvent : GameEvent
    {
        [Header("Resource settings")]
        [SerializeField] private List<GameObject> resourcePrefabs = new();
        [SerializeField] private float minSpawnRadius = 3f;
        [SerializeField] private float maxSpawnRadius = 7f;
        [SerializeField] private ResourcePickupMode pickupMode = ResourcePickupMode.AutoOnTrigger;
        [SerializeField] private float pickupLifeTimeSeconds = 30f;
        [SerializeField] private string collectedNotification = "Ресурсы подобраны";

        public override bool CanRun(EventRuntimeContext context)
        {
            return !context.IsPlayerOnBase;
        }

        protected override IEnumerator Run(EventRuntimeContext context)
        {
            if (resourcePrefabs.Count == 0 || context.Player == null)
            {
                Debug.LogWarning("ResourceFoundEvent has no resource prefabs or player reference.");
                yield break;
            }

            GameObject prefab = resourcePrefabs[Random.Range(0, resourcePrefabs.Count)];
            if (prefab == null)
            {
                yield break;
            }

            Vector3 spawnPosition = SpawnUtility.GetRandomPointNear(
                context.Player.position,
                minSpawnRadius,
                maxSpawnRadius,
                context.GroundMask);

            GameObject resource = Instantiate(prefab, spawnPosition, Quaternion.identity, context.EventRoot);
            ResourcePickup pickup = resource.GetComponent<ResourcePickup>();
            if (pickup == null)
            {
                pickup = resource.AddComponent<ResourcePickup>();
            }

            pickup.Init(pickupMode, context.Player, context.Notifications, collectedNotification, pickupLifeTimeSeconds);
            yield break;
        }
    }
}
