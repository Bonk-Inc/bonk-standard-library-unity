using UnityEngine;

namespace Bonk.BonkStandardLibrary.Settings
{
    public abstract class Setting<T> : MonoBehaviour
    {
        [SerializeField] 
        protected string settingName;
        
        protected string PlayerPrefKey;

        public abstract void SetupSetting();

        public abstract T LoadSetting();

        public abstract void SetSetting(T value);

        private void Awake()
        {
            SetupSetting();
        }
    }
}