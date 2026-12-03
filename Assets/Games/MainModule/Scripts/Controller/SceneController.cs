using System;
using Games.MainModule.UI.LoadingPanel;
using UnityEngine;
using UnityEngine.SceneManagement;
using XFABManager;
using XFGameFramework;

namespace Games.MainModule.Scripts.Controller
{
    public class SceneController : XFGameFramework.Controller
    {
        private Action _abandonPendingLoads;

        public override void OnExit()
        {
            _abandonPendingLoads?.Invoke();
            _abandonPendingLoads = null;
        }

        public void LoadScene(string sceneName, Action onLoaded, Action<string> onFailed, bool showLoadingPanel = true)
        {
            var loadingPanel = showLoadingPanel
                ? PanelLoadRecovery.TryOpen<LoadingPanel>(Module, UIType.DontDestroyUI)
                : null;
            var previousScene = SceneManager.GetActiveScene();
            var finished = false;
            void Detach()
            {
                finished = true;
                SceneManager.sceneLoaded -= OnSceneLoaded;
                _abandonPendingLoads -= Detach;
            }

            void Finish(string error)
            {
                if (finished) return;
                Detach();
                FinishSceneLoad(sceneName, loadingPanel, onLoaded, onFailed, error);
            }

            void OnSceneLoaded(Scene scene, LoadSceneMode mode)
            {
                if (mode == LoadSceneMode.Single && scene.name == sceneName)
                    Finish(null);
            }

            void OnRequestCompleted(string error)
            {
                var active = SceneManager.GetActiveScene();
                if (string.IsNullOrEmpty(error) &&
                    (!active.isLoaded || active.name != sceneName || active.handle == previousScene.handle))
                    error = $"{sceneName} 场景未加载。";

                Finish(error);
            }

            // Use scene activation rather than polling an operation that may not signal completion.
            SceneManager.sceneLoaded += OnSceneLoaded;
            _abandonPendingLoads += Detach;
            try
            {
                // Both core scenes ship in the player and can be reloaded without XFAB's request cache.
                if ((sceneName is "Menu" or "Game") && Application.CanStreamedLevelBeLoaded(sceneName))
                {
                    var load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                    if (load == null)
                        Finish($"{sceneName} 场景未加载。");
                    else
                        load.completed += _ => OnRequestCompleted(null);
                }
                else
                {
                    var request = AssetBundleManager.LoadSceneAsynchrony(Module.ProjectName, sceneName, LoadSceneMode.Single);
                    if (request == null)
                        Finish($"{sceneName} 场景未加载。");
                    else
                        request.AddCompleteEvent(result => OnRequestCompleted(result.error));
                }
            }
            catch (Exception exception)
            {
                if (finished)
                    throw;

                Debug.LogException(exception);
                Finish($"{sceneName} 场景加载失败。");
            }
        }

        private static void FinishSceneLoad(string sceneName, LoadingPanel loadingPanel, Action onLoaded, Action<string> onFailed, string error)
        {
            // A callback can synchronously unload the module and reuse this pooled panel.
            if (loadingPanel != null)
                loadingPanel.Close();
            if (string.IsNullOrEmpty(error))
            {
                try
                {
                    onLoaded?.Invoke();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                    error = $"{sceneName} 场景初始化失败。";
                }
            }

            if (!string.IsNullOrEmpty(error))
                onFailed?.Invoke(error);
        }
    }
}
