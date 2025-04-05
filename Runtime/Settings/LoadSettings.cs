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
<<<<<<< HEAD
        private Setting<bool>[] booleanSettings;

        [SerializeField]
        private Setting<int>[] numberSettings;
=======
        private Setting[] otherSettings; // IDK why we dont just have 1 array of settings, but do not want to mess with audioSettings atm
>>>>>>> 02c1e394cc251e26d608a6938bbdb2b0f468ee34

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

<<<<<<< HEAD
            foreach (var setting in booleanSettings)
            {
                setting.LoadSetting();
            }

            foreach (var setting in numberSettings) {
                setting.LoadSetting();
            }
=======
            foreach (var setting in otherSettings)
            {
                setting.LoadSetting();
            }
>>>>>>> 02c1e394cc251e26d608a6938bbdb2b0f468ee34
        }
    }
}