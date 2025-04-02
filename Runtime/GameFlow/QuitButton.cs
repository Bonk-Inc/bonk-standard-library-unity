using UnityEngine;

namespace Bonk.BonkStandardLibrary.GameFlow
{
    public class QuitButton : MonoBehaviour
    {
        private void Awake()
        {
#if UNITY_EDITOR || UNITY_WEBGL
            gameObject.SetActive(false);
#endif
        }

        public void Quit()
        {
            Application.Quit();
        }
    }   
}