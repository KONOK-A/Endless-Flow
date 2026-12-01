using System;
using System.Collections.Generic;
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
    public Module Module { get; set; }
    private ElementController ElementController => Module.LoadController<ElementController>();
    private MagicController MagicController => Module.LoadController<MagicController>();

    private void OnEnable()
    {
        EventManager.AddEvent<int>(EventConst.SelectMagic, OnSelectMagic);
    }

    private void OnDisable()
    {
        EventManager.RemoveEvent<int>(EventConst.SelectMagic, OnSelectMagic);
    }

    private void Start()
    {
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
        //检验魔法是否可以释放
        CheckRelease();
        //更新显示的视图
        UpdateView();
    }

    //检验魔法是否可以释放
    private bool CheckRelease()
    {
        var value = true;
        value = _magicInfo != null && ElementController.CheckMagicCanRelease(_magicInfo.dissipativeElements);
        return value;
    }

    private void UpdateView()
    {
        //检查一下是否查询过了
        _magicInfo ??= MagicController.GetMagicInfo(_currentSkillId);
        if (_magicInfo is null) return;
        UpdateTexts(costTexts, _magicInfo.dissipativeElements);
        UpdateTexts(gainTexts, _magicInfo.generateElements);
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
        //保险
        if (!CheckRelease())
        {
            Module.LoadPanel<ToastPanel>().SetView("无法供应所选法术需要的元素，无法施法!", 1);
            return;
        }
        EventManager.TriggerEvent(EventConst.ReleaseMagic, _currentSkillId);
    }
}
