using UnityEngine;
using UnityEngine.Events;

namespace Bonk.StandardLibrary
{
    public class Health : MonoBehaviour
    {
        [field:SerializeField]
        public int CurrentHealth { get; protected set; }

        [field:SerializeField]
        public int MaxHealth { get; protected set; } = int.MaxValue;

        [SerializeField] private bool invincible;

        public bool Invincible
        {
            get => invincible;
            set
            {
                if (invincible == value)
                    return;

                invincible = value;
                InvincibilityChanged?.Invoke(value);
            }
        }

        public UnityEvent<OnHealthChangedEventArgs> OnMaxHealthChanged;
       
        public UnityEvent<OnHealthChangedEventArgs> OnHealthChanged;
        public UnityEvent<OnHealthChangedEventArgs> OnDealth;

        public UnityEvent<bool> InvincibilityChanged;

        public void Damage(int amount)
        {
            Heal(-amount);
        }

        public void Heal(int amount)
        {
            if (Invincible && amount < 0)
                return;

            SetHealth(CurrentHealth + amount);
        }

        [ContextMenu("Kill")]
        public void Kill()
        {
            SetHealth(0);
        }

        public void SetHealth(int newHealth)
        {
            var clampedNewHealth = Mathf.Clamp(newHealth, 0, MaxHealth);
            if (CurrentHealth == clampedNewHealth)
                return;

            var oldHealth = CurrentHealth;
            CurrentHealth = clampedNewHealth;
            CallHealthChangeEvent(oldHealth, OnHealthChanged);

            if (CurrentHealth == 0)
                CallHealthChangeEvent(oldHealth, OnDealth);
        }
        
        public void SetMaxHealth(int newHealth)
        {
            var oldHealth = MaxHealth;
            MaxHealth = newHealth;
            CallHealthChangeEvent(oldHealth, OnMaxHealthChanged);
        }

        private void CallHealthChangeEvent(int oldHealth, UnityEvent<OnHealthChangedEventArgs> healthEvent)
        {
            var eventArgs = new OnHealthChangedEventArgs()
            {
                OldHealth = oldHealth,
                NewHealth = CurrentHealth,
                MaxHealth = MaxHealth,
            };
            healthEvent.Invoke(eventArgs);
        }

        public class OnHealthChangedEventArgs
        {
            public int OldHealth { get; set; }
            public int NewHealth { get; set; }
            public int MaxHealth { get; set; }
            public int Difference => OldHealth - NewHealth;
            public bool IsDead => NewHealth == 0;
        }

    }
}