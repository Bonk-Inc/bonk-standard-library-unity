using UnityEngine;

namespace Bonk.StandardLibrary.Settings
{
    public class LoadSettings : MonoBehaviour
    {
        [SerializeField] 
        private AudioSetting[] audioSettings;
        
        [SerializeField]
        private Setting[] otherSettings; // IDK why we dont just have 1 array of settings, but do not want to mess with audioSettings atm

        private void Awake()
        {
            StartCoroutine(Load());
        }

        private IEnumerator Load()
        {
            yield return new WaitForEndOfFrame();

            foreach (var setting in audioSettings)
            {
                setting.LoadSetting();
            }

            foreach (var setting in otherSettings)
            {
                setting.LoadSetting();
            }
        }
    }
}