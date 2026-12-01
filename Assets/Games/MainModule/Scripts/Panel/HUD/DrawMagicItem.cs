using System.Collections.Generic;
using System.Linq;
using Games.MainModule.Scripts.Const;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XFGameFramework;

public class DrawMagicItem : Panel,IPointerClickHandler,IPointerEnterHandler,IPointerExitHandler
{
    public TextMeshProUGUI description;
    public TextMeshProUGUI magicName;
    public Text lvText;
    public Text newText;
    public Image iconImage;
    public List<EleItem> EleItems1 = new();
    public List<EleItem> EleItems2 = new();
    public List<EleIcon> eleIcons = new();
    public List<Sprite> icons = new();
    
    private int _magicSkillID;

    private MagicController MagicController => Module.LoadController<MagicController>();
    
    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        if (param == null || param.Length == 0)
        {
            Debug.LogError("传递参数为空");
            return;
        }
        _magicSkillID = (int)param[0];
        foreach (var ele in EleItems1)
        {
            ele.gameObject.SetActive(false);
        }
        foreach (var ele in EleItems2)
        {
            ele.gameObject.SetActive(false);
        }

        transform.localScale = Vector3.one;
        InitView();
    }

    private void InitView()
    {
        var magicInfo = MagicController.GetMagicInfo(_magicSkillID);
        if (MagicController.IsExistMagic(_magicSkillID))
        {
            var proficiency = MagicController.GetCurMagicItem(_magicSkillID).proficiency;
            lvText.text = $"lv.{(proficiency + 1).ToString()}";
            newText.text = string.Empty;
        }
        else
        {
            lvText.text = "lv.0";
            newText.text = "NEW";
        }
        description.text = magicInfo.description;
        magicName.text = magicInfo.skill_name;
        iconImage.sprite = icons[_magicSkillID - 1001];
        magicName.color = ColorConst.ElementColors[magicInfo.elementType];
        for (var i = 0; i < magicInfo.dissipativeElements.Count; i++)
        {
            Sprite sprite = eleIcons.First(ele => ele.type == magicInfo.dissipativeElements[i].type).sprite;
            EleItems1[i].UpdateView(sprite, magicInfo.dissipativeElements[i].count.ToString(),
                magicInfo.dissipativeElements[i].type);
            EleItems1[i].gameObject.SetActive(true);
        }
        for (int i = 0; i < magicInfo.generateElements.Count; i++)
        {
            Sprite sprite = eleIcons.First(ele => ele.type == magicInfo.generateElements[i].type).sprite;
            EleItems2[i].UpdateView(sprite, magicInfo.generateElements[i].count.ToString(),
                magicInfo.generateElements[i].type);
            EleItems2[i].gameObject.SetActive(true);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.clickCount >= 2)
        {
            //选择该魔法，并关闭父级UI
            if (MagicController.IsExistMagic(_magicSkillID))
            {
                MagicController.AddMagicGrade(_magicSkillID);
            }
            else
            {
                MagicController.AddNewMagic(_magicSkillID);
            }
            
            GetComponentInParent<DrawMagicPanel>().Close();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = Vector3.one * 1.1f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = Vector3.one;
    }
}
