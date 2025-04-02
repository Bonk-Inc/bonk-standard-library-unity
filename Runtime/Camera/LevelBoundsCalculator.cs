using UnityEngine;
using UnityEngine.Events;

namespace Bonk.BonkStandardLibrary.Camera
{
    public class LevelBoundsCalculator : MonoBehaviour
    {
        [SerializeField] 
        private Collider2D[] colliders;

        [SerializeField]
        private Renderer[] renderers;

        public Bounds currentLevelBounds { get; private set; }

        public UnityEvent<Bounds> OnBoundsUpdated;

        private void Start()
        {
            UpdateBounds();
        }

        [ContextMenu("Update Bounds")]
        public void UpdateBounds()
        {
            currentLevelBounds = BoundsCalculationHelper.CalculateBounds2D(colliders, renderers);
            OnBoundsUpdated?.Invoke(currentLevelBounds);
        }

    }
}