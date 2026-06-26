using System.Collections;
using Anchorpoint.Gameplay;
using UnityEngine;

namespace Anchorpoint.Events
{
    [CreateAssetMenu(menuName = "Anchorpoint Events/Base Attack", fileName = "BaseAttackEvent")]
    public sealed class BaseAttackEvent : GameEvent
    {
        [Header("Attack settings")]
        [SerializeField] private GameObject npcPrefab;
        [SerializeField] private int minNpcCount = 2;
        [SerializeField] private int maxNpcCount = 3;
        [SerializeField] private float minSpawnRadius = 8f;
        [SerializeField] private float maxSpawnRadius = 14f;
        [SerializeField] private float npcLifeTimeSeconds = 12f;

        public override bool CanRun(EventRuntimeContext context)
        {
            return context.IsPlayerOnBase;
        }

        protected override IEnumerator Run(EventRuntimeContext context)
        {
            if (npcPrefab == null || context.BaseCenter == null)
            {
                Debug.LogWarning("BaseAttackEvent has no NPC prefab or base center.");
                yield break;
            }

            int count = Random.Range(minNpcCount, maxNpcCount + 1);
            for (int i = 0; i < count; i++)
            {
                Vector3 spawnPosition = SpawnUtility.GetRandomPointNear(
                    context.BaseCenter.position,
                    minSpawnRadius,
                    maxSpawnRadius,
                    context.GroundMask);

                GameObject npcObject = Instantiate(npcPrefab, spawnPosition, Quaternion.identity, context.EventRoot);
                SimpleNpc npc = npcObject.GetComponent<SimpleNpc>();
                if (npc == null)
                {
                    npc = npcObject.AddComponent<SimpleNpc>();
                }

                npc.Init(context.Player, npcLifeTimeSeconds);
            }

            yield break;
        }
    }
}
