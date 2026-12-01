using System;
using System.Collections.Generic;
using System.Linq;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XFGameFramework;


[Serializable]
public class EleIcon
{
    public ElementType type;
    public Sprite sprite;
}

public class MagicItemUI : Panel,IPointerClickHandler,IPointerEnterHandler,IPointerExitHandler
{
    public List<EleIcon> eleIcons = new();
    public List<Sprite> icons = new();
    private bool _isMonitor;
    public Text nameText;
    public Text lvText;
    public Image lvImage;
    public Image iconImage;
    public CanvasGroup canvasGroup;
    public Outline outline;
    public List<EleItem> EleItems1 = new();
    public List<EleItem> EleItems2 = new();
    private Description _description;
    private bool _isEnable;
    private bool _isSelect;
    
    public int MagicSkillID { get; private set; }
    private ElementController ElementController => Module.LoadController<ElementController>();

    protected override void Awake()
    {
        base.Awake();
        RegisterEvent<int>(EventConst.AddMagicExp, OnAddMagicExp);
    }

    private void OnAddMagicExp(int id)
    {
        if(id == 1000) return;
        if (MagicSkillID == id)
        {
            var magicInfo = Module.LoadController<MagicController>().GetMagicInfo(MagicSkillID);
            var proficiency = Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillID).proficiency;
            lvText.text = $"lv.{proficiency.ToString()}";

            if (proficiency < ConfigConst.MaxMagicProficiency)
            {
                lvImage.fillAmount = Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillID).currentExp /
                                     (float)ConfigConst.MagicProficiencyExp[proficiency];
            }
            else
            {
                lvImage.fillAmount = 1;
            }
        }
    }
    
    

    public void SetMonitor(bool b)
    {
        _isMonitor = b;
    }
    

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        SetSelect(false);
        _isMonitor = false;
        if (param == null || param.Length == 0)
        {
            return;
        }
        MagicSkillID = (int)param[0];
        foreach (var ele in EleItems1)
        {
            ele.gameObject.SetActive(false);
        }
        foreach (var ele in EleItems2)
        {
            ele.gameObject.SetActive(false);
        }
        InitView();
    }
    

    private void InitView()
    {
        if(this.IsDestroy()) return;
        if (MagicSkillID == 1000)
        {
            var magicInfo = Module.LoadController<MagicController>().GetMagicInfo(MagicSkillID);
            lvText.text = "lv.0";
            lvImage.fillAmount = 1;
            iconImage.sprite = icons[^1];
            nameText.text = magicInfo.skill_name;
            nameText.color = Color.white;
        }
        else
        {
            var magicInfo = Module.LoadController<MagicController>().GetMagicInfo(MagicSkillID);
            var proficiency = Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillID).proficiency;
            lvText.text = $"lv.{proficiency.ToString()}";
            
            if (proficiency == 4)
            {
                lvImage.fillAmount = 1;
            }
            else if(proficiency is < 4 and >= 0)
            {
                lvImage.fillAmount =
                    Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillID).currentExp /
                    (float)ConfigConst.MagicProficiencyExp[proficiency];
            }

            iconImage.sprite = icons[MagicSkillID - 1001];
            nameText.text = magicInfo.skill_name;
            nameText.color = ColorConst.ElementColors[magicInfo.elementType];
            for (var i = 0; i < magicInfo.dissipativeElements.Count; i++)
            {
                var sprite = eleIcons.First(ele => ele.type == magicInfo.dissipativeElements[i].type).sprite;
                EleItems1[i].UpdateView(sprite, magicInfo.dissipativeElements[i].count.ToString(),
                    magicInfo.dissipativeElements[i].type);
                EleItems1[i].gameObject.SetActive(true);
            }
            for (var i = 0; i < magicInfo.generateElements.Count; i++)
            {
                var sprite = eleIcons.First(ele => ele.type == magicInfo.generateElements[i].type).sprite;
                EleItems2[i].UpdateView(sprite, magicInfo.generateElements[i].count.ToString(),
                    magicInfo.generateElements[i].type);
                EleItems2[i].gameObject.SetActive(true);
            }
        }
        UpdateEnable();
    }

    public void UpdateEnable()
    {
        if(this.IsDestroy()) return;
        var value = ElementController.CheckMagicCanRelease(MagicSkillID);
        if (value)
        {
            canvasGroup.alpha = 1;
            _isEnable = true;
        }
        else
        {
            canvasGroup.alpha = 0.5f;
            _isEnable = false;
        }
    }

    public void SetSelect(bool b)
    {
        if(this.IsDestroy()) return;
        outline.enabled = b;
        _isSelect = b;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(_isEnable == false)
        {
            return;
        }
        if (_isMonitor == true)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                //传递选中事件
                EventManager.TriggerEvent(EventConst.SelectMagic, MagicSkillID);
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _description = Module.LoadPanel<Description>();
        _description.SetText(Module.LoadController<MagicController>().GetMagicInfo(MagicSkillID).description);
        _description.Position2D(transform.Position2D() + new Vector2(400, 0));
        outline.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        CloseDescription();
        if (!_isSelect)
        {
            outline.enabled = false;
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        CloseDescription();
    }

    private void CloseDescription()
    {
        if (_description != null)
            _description.Close();
        _description = null;
    }
}
