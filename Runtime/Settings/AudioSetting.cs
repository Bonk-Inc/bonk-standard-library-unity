using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.Events;

namespace Bonk.BonkStandardLibrary.Settings
{
    public class AudioSetting : Setting<float> 
    {
        [SerializeField]
        private string mixerSetting = "volume";

        [SerializeField]
        private Slider slider;

        [SerializeField]
        private AudioMixer mixer;

        [SerializeField]
        private float minDB = -80, maxDB = 0;

        [SerializeField]
        private UnityEvent onVolumeSet;

        private void SetVolume() {
            mixer.SetFloat(mixerSetting, LinearToLog(slider.value));

            SetSetting(LinearToLog(slider.value));
            onVolumeSet?.Invoke();
        }

        private float LogToLinear(float log) => Mathf.Pow(10, log / 20);

        private float LinearToLog(float linear) => Mathf.Log10(linear) * 20;

        public override float LoadSetting() 
        {
            PlayerPrefKey = $"vol_{settingName}";
            float startValue;
            if (PlayerPrefs.HasKey(PlayerPrefKey)) 
            {
                startValue = PlayerPrefs.GetFloat(PlayerPrefKey);
                mixer.SetFloat(mixerSetting, startValue);
            }
            else
            {
                mixer.GetFloat(mixerSetting, out startValue);
            }
            
            return startValue;
        }

        public override void SetupSetting()
        {
            if (slider == null) return;
            slider.maxValue = LogToLinear(maxDB);
            slider.minValue = LogToLinear(minDB);

            slider.value = LogToLinear(LoadSetting());

            slider.onValueChanged.AddListener(_ => SetVolume());
        }

        public override void SetSetting(float value) => PlayerPrefs.SetFloat(PlayerPrefKey, value);
    }
}