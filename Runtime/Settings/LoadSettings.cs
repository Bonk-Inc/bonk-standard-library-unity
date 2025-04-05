using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Bonk.StandardLibrary.Settings
{
    public class LoadSettings : MonoBehaviour
    {
        [SerializeField] 
        private AudioSetting[] audioSettings;
        
        [SerializeField]
        private Setting<bool>[] booleanSettings;

        [SerializeField]
        private Setting<int>[] numberSettings;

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

            foreach (var setting in booleanSettings)
            {
                setting.LoadSetting();
            }

            foreach (var setting in numberSettings) {
                setting.LoadSetting();
            }
        }
    }
}