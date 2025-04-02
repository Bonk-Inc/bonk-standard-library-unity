using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Bonk.BonkStandardLibrary.GameFlow.LoadingScreen
{
    public class FadeLoadingScreen : LoadingScreen
    {
        [SerializeField] 
        private float openTime = 0.5f;

        [SerializeField] 
        private Image image;

        [SerializeField] 
        private Canvas canvas;

        [SerializeField] 
        private Animator animator;

        private Action onOpen, onClose;

        private bool karel;

        public override void OpenLoadingScreen(bool showKarel, Action onOpened = null)
        {
            karel = showKarel;
            if (showKarel)
            {
                animator?.SetBool("Open", true);
                this.onOpen = onOpened;
                return;
            }

            canvas.enabled = true;
            StartCoroutine(LerpScreen(0, 1, () => { onOpened?.Invoke(); }));
        }

        public void KarelOpen()
        {
            this.onOpen?.Invoke();
        }

        public override void CloseLoadingScreen(Action onClosed = null)
        {
            if (karel)
            {
                animator?.SetBool("Open", false);
                this.onClose = onClosed;
                return;
            }

            StartCoroutine(LerpScreen(1, 0, () =>
            {
                canvas.enabled = false;
                onClosed?.Invoke();
            }));
        }

        public void KarelCLose()
        {
            this.onClose?.Invoke();
        }

        private IEnumerator LerpScreen(float from, float to, Action done = null)
        {
            float way = 0;
            while (way < 1)
            {
                way += Time.unscaledDeltaTime / openTime;
                var alpha = Mathf.Lerp(from, to, (float)Math.Sin(way * (Math.PI / 2)));
                SetAlpha(alpha);

                var waitTime = Time.timeScale == 0 ? new WaitForSecondsRealtime(0.01f) : null;
                yield return null;
            }

            done?.Invoke();
        }

        private void SetAlpha(float a)
        {
            var c = image.color;
            c.a = a;
            image.color = c;
        }
    }

}