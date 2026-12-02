using System;
using System.Collections.Generic;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.UI.ToastPanel;
using UnityEngine;
using UnityEngine.UI;
using XFGameFramework;
using Input = UnityEngine.Input;

public class MagicCircle : MonoBehaviour
{
    public Button releaseButton;
    [SerializeField] private ElementTextBinding[] costTexts = Array.Empty<ElementTextBinding>();
    [SerializeField] private ElementTextBinding[] gainTexts = Array.Empty<ElementTextBinding>();
    private int _currentSkillId;
    private MagicSkillData _magicInfo;
    internal int SelectedSkillId => _currentSkillId;
    public Module Module { get; set; }
    private MagicController MagicController => Module.LoadController<MagicController>();

    private void OnEnable()
    {
        EventManager.AddEvent<int>(EventConst.SelectMagic, OnSelectMagic);
    }

    private void OnDisable()
    {
        EventManager.RemoveEvent<int>(EventConst.SelectMagic, OnSelectMagic);
    }

    internal void ResetSelection()
    {
        _currentSkillId = 0;
        _magicInfo = null;
        UpdateTexts(costTexts, null);
        UpdateTexts(gainTexts, null);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && Time.timeScale != 0)
        {
            ReleaseMagic();
        }
    }


    private void OnSelectMagic(int id)
    {
        _currentSkillId = id;
        _magicInfo = MagicController.GetMagicInfo(_currentSkillId);
        UpdateView();
    }

    private void UpdateView()
    {
        UpdateTexts(costTexts, _magicInfo?.dissipativeElements);
        UpdateTexts(gainTexts, _magicInfo?.generateElements);
    }

    private static void UpdateTexts(ElementTextBinding[] bindings, List<Element> amounts)
    {
        foreach (var binding in bindings)
        {
            if (binding.text == null)
                continue;

            var amount = amounts?.FindLast(element => element.type == binding.element);
            binding.text.text = amount == null ? string.Empty : amount.count.ToString();
        }
    }

    public void ReleaseMagic()
    {
        if (!Module.LoadController<GameController>().CanOperateBattle)
            return;

        var tower = Module.GetView<MagicTower>();
        var error = tower != null ? tower.TryCastMagic(_currentSkillId) : "当前不能施法。";
        if (error != null)
            (Module.GetView<ToastPanel>() ?? Module.LoadPanel<ToastPanel>()).SetView(error);
    }
}
