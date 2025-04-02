using UnityEngine;
using UnityEngine.SceneManagement;

namespace Bonk.BonkStandardLibrary.GameFlow.SceneLoading
{
    public class SceneLoader : MonoBehaviour
    {

        private static SceneLoader instance;
        public static SceneLoader Instance => GetInstance();

        [SerializeField]
        private LoadingScreen.LoadingScreen loadingScreen;

        public string CurrentScene => SceneManager.GetActiveScene().name;

        private static SceneLoader GetInstance()
        {
            if (instance != null) 
                return instance;
            
            var gobj = new GameObject("Generated Scene Loader");
            instance = gobj.AddComponent<SceneLoader>();

            return instance;
        }

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void LoadSceneDirect(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        public void LoadScene(string sceneName, bool showKarel = false)
        {

            if (loadingScreen == null)
            {
                Debug.LogWarning($"No loading screen present. Loading scene {sceneName} without loading screen.");
                SceneManager.LoadScene(sceneName);
                return;
            }

            loadingScreen.OpenLoadingScreen(showKarel, () =>
            {
                var operation = SceneManager.LoadSceneAsync(sceneName);
                operation.completed += _ => loadingScreen.CloseLoadingScreen();
            });
        }

    }
}