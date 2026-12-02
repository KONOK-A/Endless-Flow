using System.Collections;
using Games.MainModule.Scripts.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using XFABManager;
using XFFSM;
using XFGameFramework;

namespace Games.MainModule.Scripts
{
    public class Main : MonoBehaviour
    {
        [SerializeField] private StartUpPanel startUpPanel;
        [SerializeField] private TipPanel tipPanel;

        public IEnumerator Start()
        {
            yield return ReadyMainModuleRes();

            // 模块启动会先切换场景，保留启动界面以便显示切换后的错误。
            Canvas startupCanvas = tipPanel.GetComponentInParent<Canvas>(true);
            DontDestroyOnLoad(gameObject);
            DontDestroyOnLoad(startupCanvas.gameObject);
            startupCanvas.sortingOrder = short.MaxValue;
            startUpPanel.ShowTip("正在启动游戏...");

            while (true)
            {
                StartUpModuleRequest request = ModuleManager.StartUpModule<MainModule>();
                yield return request;
                if (string.IsNullOrEmpty(request.error))
                    break;

                Debug.LogErrorFormat("主模块启动失败:{0}", request.error);
                yield return WaitForConfirmation("启动提示", "主模块启动失败，请重试！", "再试一次");

                // 等状态机退出后再回收模块，退出回调仍可能访问模块。
                FSMController.RemoveFSM("GameState");
                yield return null;
                ModuleManager.CloseModule<MainModule>();
            }

            // This dialog is already resident, even if the bundle supplying battle UI fails.
            ModuleManager.GetModule<MainModule>().LoadController<TowerController>().RecoveryDialog = tipPanel;
            Destroy(startUpPanel.gameObject);
            Destroy(gameObject);
        }

        private IEnumerator WaitForConfirmation(string title, string content, string confirmText)
        {
            if (EventSystem.current == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            tipPanel.ShowTips(title, content, tipPanel.Hide, () => Application.Quit(),
                btnConfirmText: confirmText, btnCancelText: "退出游戏");
            yield return new WaitWhile(() => tipPanel.gameObject.activeSelf);
        }

        private IEnumerator ReadyMainModuleRes()
        {
            while (true)
            {
                //检查资源
                CheckResUpdateRequest requestCheckRes = AssetBundleManager.CheckResUpdate("MainModule");
                yield return requestCheckRes;
                if (!string.IsNullOrEmpty(requestCheckRes.error))
                {
                    Debug.LogErrorFormat("检测资源更新失败，请重试 {0}", requestCheckRes.error);
                    yield return WaitForConfirmation("更新提示", "资源检测失败，请检测网络后重试！", "再试一次");
                    continue;
                }

                if (requestCheckRes.result.updateType == UpdateType.DontNeedUpdate) break;

                if (requestCheckRes.result.updateSize > 0)
                {
                    string updateSize = StringTools.FormatByte(requestCheckRes.result.updateSize);
                    string content = string.Format("检测到资源需要更新！\n大小：{0} 版本：{1}", requestCheckRes.result.version,
                        updateSize);
                    yield return WaitForConfirmation("更新提示", content, "更新资源");
                }

                //准备资源
                ReadyResRequest requestReadyRes = AssetBundleManager.ReadyRes(requestCheckRes.result);

                while (!requestReadyRes.isDone)
                {
                    yield return null;
                    switch (requestReadyRes.ExecutionType)
                    {
                        case ExecutionType.None:
                            break;
                        case ExecutionType.Download: //下载资源
                            startUpPanel.ShowTip("正在下载资源..." + "  " + requestReadyRes.CurrentSpeed);
                            // request_ReadyRes.DownloadedSize;
                            // request_ReadyRes.NeedDownloadedSize;
                            // request_ReadyRes.CurrentSpeed;
                            break;
                        case ExecutionType.Decompression: //解压资源
                            startUpPanel.ShowTip("正在解压资源...");
                            break;
                        case ExecutionType.Verify: //校验资源
                            startUpPanel.ShowTip("正在校验资源...");
                            break;
                        case ExecutionType.ExtractLocal: //释放资源
                            startUpPanel.ShowTip("正在释放资源...");
                            break;
                    }

                    startUpPanel.UpdateProgress(requestReadyRes.progress);
                }

                if (string.IsNullOrEmpty(requestReadyRes.error))
                {
                    //资源加载成功
                    break;
                }

                Debug.LogErrorFormat("资源准备失败，请重试 {0}", requestReadyRes.error);
                yield return WaitForConfirmation("更新提示", "资源准备失败，请检测网络后重试！", "再试一次");
                yield return new WaitForSecondsRealtime(2f);
            }
        }
    }
}


