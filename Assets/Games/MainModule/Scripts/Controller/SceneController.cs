using System;
using System.Collections;
using Games.MainModule.UI.LoadingPanel;
using UnityEngine;
using UnityEngine.SceneManagement;
using XFABManager;
using XFGameFramework;

namespace Games.MainModule.Scripts.Controller
{
    public class SceneController : XFGameFramework.Controller
    {
        public void LoadScene(string sceneName, Action onLoaded)
        {
            CoroutineStarter.Start(LoadSceneExecute(sceneName, onLoaded));
        }

        private IEnumerator LoadSceneExecute(string sceneName, Action onLoaded)
        {
            LoadingPanel loadingPanel = Module.LoadPanel<LoadingPanel>(UIType.DontDestroyUI);
            AsyncOperation loadScene =
                AssetBundleManager.LoadSceneAsync(Module.ProjectName, sceneName, LoadSceneMode.Single);
            //loadScene.allowSceneActivation = false; 可以处理任意键按下继续的逻辑
            while (!loadScene.isDone)
            {
                loadingPanel.UpdateLoadProgress(loadScene.progress);
                yield return null;
            }

            loadingPanel.UpdateLoadProgress(1);
            var panel = loadingPanel;
            yield return new WaitUntil(() => panel.IsDone);
            onLoaded?.Invoke();
            //关闭加载界面
            if (loadingPanel == null) yield break;
            loadingPanel.Close();
        }
    }
}
