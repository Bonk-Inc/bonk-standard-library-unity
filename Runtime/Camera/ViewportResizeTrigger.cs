using UnityEngine;

namespace Bonk.BonkStandardLibrary.Camera
{
    public class ViewportResizeTrigger : MonoBehaviour
    {
        private int previousScreenWidth = Screen.width;
        private int previousScreenHeight = Screen.height;

        [SerializeField]
        private CameraFocus focus;

        void Update()
        {
            if (previousScreenHeight != Screen.height || previousScreenWidth != Screen.width)
                focus?.ReFocusInstant();

            previousScreenWidth = Screen.width;
            previousScreenHeight = Screen.height;
        }
    }
}