using System;
using System.Collections;
using UnityEngine;

namespace Bonk.BonkStandardLibrary
{
    public class GameTimer : MonoBehaviour
    {
        public static GameTimer Instance { get; private set; }
    
        public int SecondsElapsed { get; private set; }

        public event Action<TimerEventType, int> OnTimerStateChange;

        private Coroutine _timerCoroutine;
    
        private void Awake()
        {
            if (null != Instance && Instance != this)
                Destroy(this);
            else
                Instance = this;

            DontDestroyOnLoad(gameObject);
        }

        public void StartTimer()
        {
            _timerCoroutine ??= StartCoroutine(IncrementTimer());
            OnTimerStateChange?.Invoke(TimerEventType.TimerStarted, Instance.SecondsElapsed);
        }

        public void PauseTimer()
        {
            if (null == _timerCoroutine)
                return;
        
            StopCoroutine(_timerCoroutine);
            _timerCoroutine = null;
        
            OnTimerStateChange?.Invoke(TimerEventType.TimerPaused, Instance.SecondsElapsed);
        }

        public void StopTimer()
        {
            if (null != _timerCoroutine)
                StopCoroutine(_timerCoroutine);
        
            OnTimerStateChange?.Invoke(TimerEventType.TimerStopped, Instance.SecondsElapsed);
        
            Instance.SecondsElapsed = 0;
            _timerCoroutine = null;
        }

        private IEnumerator IncrementTimer()
        {
            while (true)
            {
                Instance.SecondsElapsed++;
                yield return new WaitForSeconds(1f);
            }
        }

        public enum TimerEventType
        {
            TimerStarted,
            TimerPaused,
            TimerStopped,
        }
    }
}
