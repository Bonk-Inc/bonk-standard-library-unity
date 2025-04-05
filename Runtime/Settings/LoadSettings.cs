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
            foreach (var setting in audioSettings)
            {
                setting.LoadSetting();
            }
        }
    }
}