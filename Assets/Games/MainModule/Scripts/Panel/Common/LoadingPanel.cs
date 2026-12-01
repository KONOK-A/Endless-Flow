using System;
using UnityEngine;
using XFGameFramework;

namespace Games.MainModule.UI.LoadingPanel
{
    public class LoadingPanel : Panel
    {
        private float TargetProgress;
        private float currentProgress;
        public override void OnLoaded(params object[] param)
        {
            base.OnLoaded(param);
            //默认进度为零
            currentProgress = 0;
        }

        public bool IsDone => currentProgress - 1 > 0.01f;

        public void UpdateLoadProgress(float value)
        {
            TargetProgress = value;
        }

        private void Update()
        {
            if (currentProgress <= TargetProgress + 0.01f)
            {
                currentProgress += Time.deltaTime  / 1.5f;
            }
        }

    }
}
