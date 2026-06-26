using System.Collections;
using Anchorpoint.Gameplay;
using UnityEngine;

namespace Anchorpoint.Events
{
    [CreateAssetMenu(menuName = "Anchorpoint Events/Ambush", fileName = "AmbushEvent")]
    public sealed class AmbushEvent : GameEvent
    {
        [Header("Ambush settings")]
        [SerializeField] private GameObject npcPrefab;
        [SerializeField] private float minSpawnRadius = 4f;
        [SerializeField] private float maxSpawnRadius = 8f;
        [SerializeField] private float npcLifeTimeSeconds = 10f;

        public override bool CanRun(EventRuntimeContext context)
        {
            return !context.IsPlayerOnBase;
        }

        protected override IEnumerator Run(EventRuntimeContext context)
        {
            if (npcPrefab == null || context.Player == null)
            {
                Debug.LogWarning("AmbushEvent has no NPC prefab or player reference.");
                yield break;
            }

            Vector3 spawnPosition = SpawnUtility.GetRandomPointNear(
                context.Player.position,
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
    }
}
