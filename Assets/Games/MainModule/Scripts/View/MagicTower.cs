using System;
using System.Collections.Generic;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.SkillSystem;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class MagicTower : View,IEquippableSkill
{
    public Dictionary<int, SkillBase> Skills { get; private set; }
    private MagicController MagicController => Module.LoadController<MagicController>();
    private SpriteRenderer _pulse;
    private double _pulseStarted;
    private Color _pulseColor;
    private Vector2 _pulseSize;
    internal SpellCast PendingCast { get; private set; }
    public static Vector2 GlobalPos { get; private set; } = Vector2.zero;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Skills = new Dictionary<int, SkillBase>();
        if (_pulse) _pulse.enabled = false;
    }

    private void Update()
    {
        GlobalPos = this.Position2D();
        if (!_pulse || !_pulse.enabled) return;
        var elapsed = (float)(Time.timeAsDouble - _pulseStarted) / 0.37f;
        if (elapsed >= 1f)
        {
            _pulse.enabled = false;
            return;
        }
        float size = 1f + elapsed * 0.48f;
        _pulse.transform.localScale = new Vector3(_pulseSize.x * size, _pulseSize.y * size, 1f);
        var color = _pulseColor;
        color.a *= 1f - elapsed;
        _pulse.color = color;
    }

    internal void ShowHealing() => ShowPulse(new Color(0.30f, 0.59f, 0.36f, 0.88f), new Vector2(2.1f, 1.46f));
    internal void ShowDamage() => ShowPulse(new Color(0.69f, 0.29f, 0.20f, 0.83f), new Vector2(1.82f, 1.12f));

    private void ShowPulse(Color color, Vector2 size)
    {
        if (!_pulse)
        {
            var art = GetComponentInChildren<SpriteRenderer>();
            if (!art) return;
            _pulse = SpellInk.CreateRenderer(transform, art.sharedMaterial, "Tower impact ink");
            _pulse.sortingLayerName = "Magic";
            _pulse.sortingOrder = 1;
        }
        _pulseColor = color;
        _pulseSize = size;
        _pulseStarted = Time.timeAsDouble;
        _pulse.color = color;
        _pulse.transform.localScale = new Vector3(size.x, size.y, 1f);
        _pulse.enabled = true;
    }
    

    internal void InitializeSpells(MagicArchive archive)
    {
        SkillManager.RemoveSkills(this);
        MagicController.InitializeProgress(archive);
        foreach (var id in MagicController.GetCurrentMagics())
            EquipSpell(id);
        EventManager.TriggerEvent(EventConst.MagicListChange);
    }

    internal void EquipSpell(int id)
    {
        // XF inserts the skill before resetting it. A missing list would throw on
        // both reset and removal, preventing an incomplete round from being closed.
        if (MagicController.GetMagicInfo(id)?.canbe_released_at_the_same_time == null)
            throw new InvalidOperationException($"法术 {id} 的并行施法配置缺失。");
        SkillManager.AddSkills(this, id);
    }
    
    

    public bool IsCanRelease()
    {
        return Module?.LoadController<GameController>().CanOperateBattle == true;
    }

    internal string GetCastAvailability(int id) => CheckCast(id, out _, out _, out _, out _);

    private string CheckCast(int id, out BattleSpell spell, out MagicSkillData info, out int rank, out EnemyBase target)
    {
        spell = null;
        info = null;
        target = null;
        rank = 0;
        if (!IsCanRelease())
            return "当前不能施法。";
        if (Skills == null || !Skills.TryGetValue(id, out var skill) || skill is not BattleSpell battleSpell ||
            skill.SkillData is not MagicSkillData data)
            return "请先选择法术。";

        if (PendingCast != null || skill.IsReleasing || skill.ReleaseSkillStatus == ReleaseSkillStatus.OtherReleasing)
            return "正在施法。";
        if (!skill.IsCooldown)
            return "法术冷却中。";
        var progress = MagicController.GetCurMagicItem(id);
        if (progress == null || progress.proficiency is < 0 or > ConfigConst.MaxMagicProficiency ||
            !data.IsCastConfigurationValid())
            return "法术配置有误。";
        if (!Module.LoadController<ElementController>().CheckMagicCanRelease(data.dissipativeElements))
            return "元素不足，无法施法。";
        if (battleSpell.NeedsTarget)
        {
            var origin = this.Position2D();
            target = EnemyGenerator.GetClosestEnemy(origin);
            if (!target)
                return "没有可攻击的目标。";
            if (!battleSpell.CanReach(origin, target, data, progress.proficiency))
                return "目标超出射程。";
        }

        spell = battleSpell;
        info = data;
        rank = progress.proficiency;
        return null;
    }

    internal string TryCastMagic(int id)
    {
        var unavailable = CheckCast(id, out var skill, out var info, out var rank, out var target);
        if (unavailable != null)
            return unavailable;

        var cast = new SpellCast(this, info, rank, target);
        var game = Module.LoadController<GameController>();
        var elements = Module.LoadController<ElementController>();
        PendingCast = cast;
        try
        {
            try
            {
                if (skill.Release() != ReleaseSkillStatus.Success)
                    cast.Error = "法术尚未就绪。";

                // XF's release callbacks may throw or leave the battle. Resolve these before
                // any irreversible change, especially the anchor's write to the current slot.
                if (cast.Error == null)
                {
                    if (!game.CanOperateBattle)
                        cast.Error = "当前不能施法。";
                    else if (!elements.CanPay(cast))
                        cast.Error = "元素不足，无法施法。";
                    else
                        cast.Error = skill.Commit(this);
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"法术 {id} 准备失败：{exception.Message}");
                cast.Error = "法术加载失败，请重试。";
            }

            if (cast.Error != null)
            {
                cast.Cancel();
                skill.Interrupt();
                skill.IsCooldown = true;
                return cast.Error;
            }

            game.AddTransCount(elements.ApplyMagicElements(cast));
            game.AddReleaseMagicCount();
            bool expChanged = MagicController.ApplyCastExp(id, ConfigConst.UseMagicExp);
            cast.Start();
            elements.NotifyInventoryChanged();
            if (game.IsBattleActive)
            {
                Module.LoadController<AudioController>().PlaySpellSound(AduioConst.施术, 0.10f, 0.42f);
                if (expChanged)
                {
                    try
                    {
                        EventManager.TriggerEvent(EventConst.AddMagicExp, id);
                    }
                    catch (Exception exception)
                    {
                        Debug.LogException(exception);
                    }
                }
            }
            return null;
        }
        finally
        {
            PendingCast = null;
        }
    }
}
