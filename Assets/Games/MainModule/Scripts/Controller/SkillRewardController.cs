using System.Collections.Generic;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.UI;
using Games.MainModule.UI.PausePanel;
using UnityEngine;
using XFGameFramework;

public class SkillRewardController : Controller
{
    private readonly Queue<int> _pendingSkillRewards = new();
    private DrawMagicPanel _skillRewardPanel;
    private PausePanel _rewardRecovery;
    private TipPanel RecoveryDialog => ((Games.MainModule.MainModule)Module).RecoveryDialog;
    private Timer _showRewardTimer;
    private GameController Game => Module.LoadController<GameController>();
    internal bool HasSkillRewards => _skillRewardPanel != null || _pendingSkillRewards.Count > 0;

    internal void Enqueue(int grade)
    {
        _pendingSkillRewards.Enqueue(grade);
        Game.SetPaused(this, true);
        if (!_skillRewardPanel)
            ScheduleSkillReward();
    }

    private void ScheduleSkillReward()
    {
        // An immediate hit can level the tower before the cast grants its own proficiency.
        if (!_rewardRecovery && !(RecoveryDialog && RecoveryDialog.gameObject.activeSelf))
            _showRewardTimer ??= TimerManager.DelayFrame(ShowNextSkillReward);
    }

    private void ShowNextSkillReward()
    {
        _showRewardTimer = null;
        if (!Game.CanClaimSkillReward)
            return;

        var magic = Module.LoadController<MagicController>();
        while (_pendingSkillRewards.TryPeek(out var grade))
        {
            var choices = magic.GetDrawMagics(grade);
            if (choices.Count == 0)
            {
                _pendingSkillRewards.Dequeue();
                continue;
            }

            if (!TryShowSkillReward(choices))
                OfferRewardRetry();
            return;
        }

        ClearSkillRewards();
        Game.CompleteVictory();
    }

    private bool TryShowSkillReward(List<int> choices)
    {
        try
        {
            if (!_skillRewardPanel)
                _skillRewardPanel = PanelLoadRecovery.TryOpen<DrawMagicPanel>(Module);
            if (_skillRewardPanel && _skillRewardPanel.isActiveAndEnabled &&
                _skillRewardPanel.TrySetDrawMagics(choices, ChooseSkillReward))
                return true;
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception);
        }

        PanelLoadRecovery.Discard(_skillRewardPanel);
        _skillRewardPanel = null;
        return false;
    }

    private void OfferRewardRetry()
    {
        _rewardRecovery = PausePanel.TryOpen(Module, RetryReward);
        if (_rewardRecovery) return;

        if (RecoveryDialog)
        {
            RecoveryDialog.ShowTips("奖励加载失败", "本局未保存。可以重试领取，或返回主菜单保留上次存档。",
                RetryReward, () => Game.ReturnToMenu(), btnConfirmText: "重试领取", btnCancelText: "返回主菜单");
            return;
        }

        Game.ReturnToMenu("领奖和恢复界面均无法加载。已保留上次存档。");
    }

    private void RetryReward()
    {
        _rewardRecovery = null;
        if (RecoveryDialog && RecoveryDialog.gameObject.activeSelf)
            RecoveryDialog.Hide();
        // A failed skill-list notification may have cleared the old HUD cards
        // before the grant rolled back. Restore them before accepting another choice.
        try
        {
            EventManager.TriggerEvent(EventConst.MagicListChange);
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception);
            if (Game.CanClaimSkillReward)
                OfferRewardRetry();
            return;
        }
        if (Game.CanClaimSkillReward)
            ScheduleSkillReward();
    }

    private bool ChooseSkillReward(int skillId)
    {
        if (!Game.CanClaimSkillReward || _pendingSkillRewards.Count == 0)
            return false;

        var magic = Module.LoadController<MagicController>();
        var panel = _skillRewardPanel;
        try
        {
            if (!magic.AddNewMagic(skillId) && !magic.AddMagicGrade(skillId))
            {
                ScheduleSkillReward();
                return false;
            }
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception);
            if (_skillRewardPanel == panel && Game.CanClaimSkillReward)
            {
                _skillRewardPanel = null;
                PanelLoadRecovery.Discard(panel);
                OfferRewardRetry();
            }
            return false;
        }

        // Synchronous XF notifications may have ended the round and cleared its queue.
        if (_skillRewardPanel != panel || _pendingSkillRewards.Count == 0)
            return true;
        _pendingSkillRewards.Dequeue();
        // Let the click finish before reusing the card objects for the next reward.
        ScheduleSkillReward();
        return true;
    }

    internal void ClearSkillRewards()
    {
        ClearPending();
        if (_rewardRecovery)
            _rewardRecovery.Close();
        _rewardRecovery = null;
        if (_skillRewardPanel)
            _skillRewardPanel.Close();
        _skillRewardPanel = null;
        Game.SetPaused(this, false);
    }

    private void ClearPending()
    {
        _showRewardTimer?.Abort();
        _showRewardTimer = null;
        _pendingSkillRewards.Clear();
        if (RecoveryDialog && RecoveryDialog.gameObject.activeSelf)
            RecoveryDialog.Hide();
    }

    public override void OnExit()
    {
        // XF already cleared the module's views. The startup dialog isn't one of them.
        ClearPending();
        _rewardRecovery = null;
        _skillRewardPanel = null;
    }
}
