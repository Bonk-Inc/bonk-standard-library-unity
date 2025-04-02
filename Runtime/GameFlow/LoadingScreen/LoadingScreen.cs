using System;
using UnityEngine;

namespace Bonk.BonkStandardLibrary.GameFlow.LoadingScreen
{
    public abstract class LoadingScreen : MonoBehaviour
    {
        public abstract void OpenLoadingScreen(bool showKarel, Action onOpened = null);
        public abstract void CloseLoadingScreen(Action onClosed = null);
    }
}