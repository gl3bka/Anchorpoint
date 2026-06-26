using UnityEngine;

namespace Anchorpoint.Events
{
    public sealed class PlayerLocationTracker : MonoBehaviour
    {
        [SerializeField] private bool startsOnBase = true;

        public bool IsPlayerOnBase { get; private set; }

        private void Awake()
        {
            IsPlayerOnBase = startsOnBase;
        }

        public void SetOnBase(bool value)
        {
            IsPlayerOnBase = value;
        }
    }
}
