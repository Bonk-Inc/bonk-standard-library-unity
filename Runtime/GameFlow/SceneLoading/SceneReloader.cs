using UnityEngine;

namespace Bonk.BonkStandardLibrary.GameFlow.SceneLoading
{
    public class SceneReloader : MonoBehaviour
    {
        private SceneLoader loader;

        private void Start()
        {
            loader = SceneLoader.Instance;
        }

        public void LoadScene(string sceneName)
        {
            loader.LoadScene(sceneName);
        }

        public void ReloadScene()
        {
            loader.LoadScene(loader.CurrentScene);
        }

        public void ReloadSceneDirect()
        {
            loader.LoadSceneDirect(loader.CurrentScene);
        }
    }
}