using System.Collections;
using UnityEngine;

namespace Anchorpoint.Gameplay
{
    public sealed class SimpleNpc : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2.8f;
        [SerializeField] private float stopDistance = 1.3f;
        [SerializeField] private float turnSpeed = 8f;

        private Transform _target;
        private Coroutine _lifeRoutine;

        public void Init(Transform target, float lifeTimeSeconds)
        {
            _target = target;

            if (_lifeRoutine != null)
            {
                StopCoroutine(_lifeRoutine);
            }

            _lifeRoutine = StartCoroutine(LifeTimer(lifeTimeSeconds));
        }

        private void Update()
        {
            if (_target == null)
            {
                return;
            }

            Vector3 toTarget = _target.position - transform.position;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude <= stopDistance * stopDistance)
            {
                return;
            }

            Vector3 direction = toTarget.normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        private IEnumerator LifeTimer(float lifeTimeSeconds)
        {
            yield return new WaitForSeconds(lifeTimeSeconds);

            if (this != null)
            {
                Destroy(gameObject);
            }
        }
    }
}
