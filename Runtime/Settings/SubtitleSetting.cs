using System;
using UnityEngine;
using TMPro;

namespace Bonk.BonkStandardLibrary.Settings
{
    public class SubtitleSetting : Setting<int>
    {
        [SerializeField] 
        private TextMeshProUGUI optionText;
        
        [SerializeField] 
        private string defaultText = "Subtitle Size: ";

        [SerializeField] 
        private int defaultValue = 36;

        [SerializeField]
        private SubSettingInfo[] options;

        [SerializeField] 
        private TextMeshProUGUI subtitleText;

        private SubSettingInfo currentOption;
        
        public override int LoadSetting()
        {
            PlayerPrefKey = $"setting_{settingName}";
            var returnValue = defaultValue;
            if (PlayerPrefs.HasKey(PlayerPrefKey))
            {
                returnValue = PlayerPrefs.GetInt(PlayerPrefKey);
            }

            return returnValue;
        }

        public override void SetSetting(int value)
        {
            PlayerPrefs.SetInt(PlayerPrefKey, value);
        }

        public override void SetupSetting()
        {
            var val = LoadSetting();
            currentOption = options[FindOption(val)];
            UpdateSettings(currentOption);
        }

        public void ChooseNextOption()
        {
            var pos = FindOption(currentOption.Value);
            var next = (pos + 1) % options.Length;
            UpdateSettings(options[next]);
            SetSetting(options[next].Value);
        }

        private void UpdateSettings(SubSettingInfo option)
        {
            if (optionText != null) optionText.text = defaultText + option.Tag;
            if (subtitleText != null) subtitleText.fontSize = option.Value;
            currentOption = option;
        }

        private int FindOption(int value)
        {
            for (var i = 0; i < options.Length; i++)
            {
                if (value == options[i].Value) return i;
            }

            return 0;
        }
    }
    
    [Serializable]
    public class SubSettingInfo
    {
        [SerializeField]
        private int value;
        
        [SerializeField] 
        private string tag;

        public int Value => value;
        public string Tag => tag;
    }
}