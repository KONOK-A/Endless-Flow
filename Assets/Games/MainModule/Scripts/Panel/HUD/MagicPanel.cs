using System.Collections.Generic;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XFGameFramework;

public class MagicPanel : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    public GameObject magicItemUIRoot;
    private readonly List<MagicItemUI> _magicItemUIList = new();
    public Module Module { get; set; }
    private bool _isMonitor;
    

    private void OnEnable()
    {
        EventManager.AddEvent(EventConst.ElementStoreChange, UpdateItemUI);
        EventManager.AddEvent<int>(EventConst.SelectMagic, ShowSelection);
    }

    private void OnDisable()
    {
        EventManager.RemoveEvent(EventConst.ElementStoreChange, UpdateItemUI);
        EventManager.RemoveEvent<int>(EventConst.SelectMagic, ShowSelection);
        if (_isMonitor)
            Module?.LoadController<GameController>().SetBattleSlowMotion(false);
        ClearMagicItemUI();
    }
    
    public void SetMonitor(bool isMonitor)
    {
        _isMonitor = isMonitor;
    }
    
    public void ClearMagicItemUI()
    {
        foreach (var item in _magicItemUIList)
        {
            if (item != null)
                item.Close();
        }
        _magicItemUIList.Clear();
    }

    public void AddMagicItemUI(List<int> magicIDList)
    {
        if (magicIDList == null)
        {
            Debug.LogError("magicIDList is null");
            return;
        }
        try
        {
            foreach (var id in magicIDList)
                AddMagicItemUI(id);
        }
        catch
        {
            // XF may have parented the last card before its OnLoaded threw.
            foreach (var card in magicItemUIRoot.GetComponentsInChildren<MagicItemUI>(true))
                PanelLoadRecovery.Discard(card);
            _magicItemUIList.Clear();
            throw;
        }
    }

    private void AddMagicItemUI(int magicID)
    {
        var magicItem =
            Module.LoadPanel<MagicItemUI>("MagicItemUI", UIType.UI, magicItemUIRoot.transform, magicID);
        if (!magicItem || !magicItem.isActiveAndEnabled || !magicItem.Button)
            throw new System.InvalidOperationException($"法术卡 {magicID} 加载失败。");
        magicItem.SetMonitor(_isMonitor);
        if (_isMonitor && (!magicItem.Button.IsActive() || !magicItem.Button.IsInteractable()))
            throw new System.InvalidOperationException($"法术卡 {magicID} 无法选择。");
        if (!_magicItemUIList.Contains(magicItem))
        {
            _magicItemUIList.Add(magicItem);
        }
    }

    internal void LinkCardNavigation(Button releaseButton)
    {
        // Off-screen cards still belong to the list; automatic navigation jumps to the HUD.
        for (var i = 0; i < _magicItemUIList.Count; i++)
        {
            _magicItemUIList[i].Button.navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnUp = i > 0 ? _magicItemUIList[i - 1].Button : null,
                selectOnDown = i + 1 < _magicItemUIList.Count ? _magicItemUIList[i + 1].Button : releaseButton,
                selectOnRight = releaseButton
            };
        }
    }

    private void UpdateItemUI()
    {
        foreach (var magicItemUI in _magicItemUIList)
        {
            magicItemUI.UpdateEnable();
        }
    }

    internal void ShowSelection(int magicID)
    {
        foreach (var item in _magicItemUIList)
        {
            if (item.MagicSkillID == magicID)
            {
                item.SetSelect(true);
            }
            else
            {
                item.SetSelect(false);
            }
        }
    }
    
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_isMonitor)
            Module?.LoadController<GameController>().SetBattleSlowMotion(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_isMonitor)
            Module?.LoadController<GameController>().SetBattleSlowMotion(false);
    }
}
