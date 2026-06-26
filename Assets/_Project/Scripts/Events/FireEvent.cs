using System.Collections;
using UnityEngine;

namespace Anchorpoint.Events
{
    [CreateAssetMenu(menuName = "Anchorpoint Events/Fire", fileName = "FireEvent")]
    public sealed class FireEvent : GameEvent
    {
        [Header("Fire settings")]
        [SerializeField] private GameObject firePrefab;
        [SerializeField] private float spawnRadius = 5f;
        [SerializeField] private float lifeTimeSeconds = 10f;

        public override bool CanRun(EventRuntimeContext context)
        {
            return context.IsPlayerOnBase;
        }

        protected override IEnumerator Run(EventRuntimeContext context)
        {
            if (firePrefab == null || context.BaseCenter == null)
            {
                Debug.LogWarning("FireEvent has no fire prefab or base center.");
                yield break;
            }

            Vector3 spawnPosition = SpawnUtility.GetRandomPointNear(
                context.BaseCenter.position,
                0f,
                spawnRadius,
                context.GroundMask);

            GameObject fire = Instantiate(firePrefab, spawnPosition, Quaternion.identity, context.EventRoot);
            yield return new WaitForSeconds(lifeTimeSeconds);

            if (fire != null)
            {
                Destroy(fire);
            }
        }
    }
}
