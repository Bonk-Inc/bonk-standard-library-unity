using UnityEngine;
using UnityEngine.UI;

namespace Bonk.StandardLibrary.Settings
{
    public class BooleanSetting : Setting<bool>
    {
        public const int PLayerPrefBoolTrue = 1;
        public const int PLayerPrefBoolFalse = 0;

        [SerializeField]
        private Toggle toggle;

        public override bool LoadSetting()
        {
            PlayerPrefKey = $"setting_{settingName}";
            var intValue = 0;
            if (PlayerPrefs.HasKey(PlayerPrefKey))
            {
                intValue = PlayerPrefs.GetInt(PlayerPrefKey);
            } else {
                intValue = ToIntValue(defaultValue);
                PlayerPrefs.SetInt(PlayerPrefKey, intValue);
            }

            var returnValue = intValue != PLayerPrefBoolFalse;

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
            return value ? PLayerPrefBoolTrue : PLayerPrefBoolFalse;
        }
    }
}