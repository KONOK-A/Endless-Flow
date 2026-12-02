using System.Collections.Generic;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using UnityEngine.EventSystems;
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
        foreach (var id in magicIDList)
        {
            AddMagicItemUI(id);
        }
    }

    private void AddMagicItemUI(int magicID)
    {
        var magicItem =
            Module.LoadPanel<MagicItemUI>("MagicItemUI", UIType.UI, magicItemUIRoot.transform, magicID);
        magicItem.SetMonitor(_isMonitor);
        if (!_magicItemUIList.Contains(magicItem))
        {
            _magicItemUIList.Add(magicItem);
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
