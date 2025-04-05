using System;
using UnityEngine;
using TMPro;

namespace Bonk.StandardLibrary.Settings
{
    public class SubtitleSetting : Setting<bool>
    {
        public const int PLAYERPREF_BOOL_TRUE = 1;
        public const int PLAYERPREF_BOOL_FALSE = 0;

        [SerializeField]
        private Toggle toggle;

        public override bool LoadSetting()
        {
            PlayerPrefKey = $"setting_{settingName}";
            var intValue = defaultValue;
            if (PlayerPrefs.HasKey(PlayerPrefKey))
            {
                intValue = PlayerPrefs.GetInt(PlayerPrefKey);
            } else {
                intValue = ToIntValue(defaultValue);
                PlayerPrefs.SetInt(PlayerPrefKey, intValue);
            }

            var returnValue = intValue != PLAYERPREF_BOOL_FALSE;

            toggle.isOn = returnValue;
            return returnValue;
        }

        public override void SetSetting(bool value)
        {
            var intValue = ToIntValue(value);
            PlayerPrefs.SetInt(PlayerPrefKey, intValue);
        }

        public override void SetupSetting()
        {
            var val = LoadSetting();
            toggle.onValueChanged.AddListener(SetSetting);
        }

        private int ToIntValue(bool value) {
            return value ? PLAYERPREF_BOOL_TRUE : PLAYERPREF_BOOL_FALSE;
        }
    }
}