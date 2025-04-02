using UnityEngine;

namespace Bonk.BonkStandardLibrary.GameFlow.SceneLoading
{
    public class UISceneLoader : MonoBehaviour
    {
        private SceneLoader loader;

        private void Start() {
            loader = SceneLoader.Instance;
        }

        public void LoadScene(string sceneName){
            loader.LoadScene(sceneName);
        }

        public void LoadSceneDirect(string sceneName){
            loader.LoadSceneDirect(sceneName);
        }
    }
}