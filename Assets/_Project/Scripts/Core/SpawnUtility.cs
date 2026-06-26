using UnityEngine;

namespace Anchorpoint.Events
{
    public static class SpawnUtility
    {
        private const float RayHeight = 30f;
        private const float RayDistance = 80f;

        public static Vector3 GetRandomPointNear(Vector3 center, float minRadius, float maxRadius, LayerMask groundMask)
        {
            float radius = Random.Range(minRadius, maxRadius);
            float angle = Random.Range(0f, Mathf.PI * 2f);
            Vector2 circle = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            Vector3 point = center + new Vector3(circle.x, 0f, circle.y);

            Vector3 rayOrigin = point + Vector3.up * RayHeight;
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, RayDistance, groundMask))
            {
                point.y = hit.point.y;
            }

            return point;
        }
    }
}
