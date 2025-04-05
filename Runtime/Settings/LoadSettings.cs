using UnityEngine;

namespace Bonk.StandardLibrary.Settings
{
    public class LoadSettings : MonoBehaviour
    {
        [SerializeField] 
        private AudioSetting[] audioSettings;
        
        [SerializeField]
        private SubtitleSetting subtitleSetting;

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

            subtitleSetting?.LoadSetting();
        }
    }
}