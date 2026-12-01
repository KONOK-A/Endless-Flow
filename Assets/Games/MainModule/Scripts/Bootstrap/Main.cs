using System.Collections;
using Games.MainModule.Scripts.UI;
using UnityEngine;
using XFABManager;
using XFGameFramework;

namespace Games.MainModule.Scripts
{
    public class Main : MonoBehaviour
    {
        [SerializeField] private StartUpPanel startUpPanel;
        [SerializeField] private TipPanel tipPanel;

        public IEnumerator Start()
        {
            yield return StartCoroutine(ReadyMainModuleRes());
            //启动模块
            StartUpModuleRequest request = ModuleManager.StartUpModule<MainModule>();
            yield return request;
            if (!string.IsNullOrEmpty(request.error))
            {
                Debug.LogErrorFormat("主模块启动失败:{0}", request.error);
            }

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
                    //ShowTip
                    string Content = string.Format("资源检测失败，请检测网络后重试!");
                    tipPanel.ShowTips("更新提示", Content, () => tipPanel.Hide(), () => Application.Quit(), true, "再试一次",
                        "退出游戏");
                    yield return new WaitWhile(() => tipPanel.gameObject.activeSelf == true);
                    continue;
                }

                if (requestCheckRes.result.updateType == UpdateType.DontNeedUpdate) break;

                if (requestCheckRes.result.updateSize > 0)
                {
                    //ShowTip
                    string updateSize = StringTools.FormatByte(requestCheckRes.result.updateSize);
                    string Content = string.Format("检测到资源需要更新！\n大小：{0} 版本：{1}", requestCheckRes.result.version,
                        updateSize);
                    tipPanel.ShowTips("更新提示", Content, () => tipPanel.Hide(), () => Application.Quit(), true,
                        "更新资源", "退出游戏");
                    yield return new WaitWhile(() => tipPanel.gameObject.activeSelf == true);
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

                {
                    Debug.LogErrorFormat("资源准备失败，请重试 {0}", requestCheckRes.error);
                    //ShowTip
                    string Content = "资源准备失败，请检测网络后重试!";
                    tipPanel.ShowTips("更新提示", Content, () => tipPanel.Hide(), () => Application.Quit(), true, "再试一次",
                        "退出游戏");
                    yield return new WaitWhile(() => tipPanel.gameObject.activeSelf == true);
                    yield return new WaitForSecondsRealtime(2f);
                }
            }
        }
    }
}


