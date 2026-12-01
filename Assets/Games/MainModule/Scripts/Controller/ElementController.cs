

using System.Collections.Generic;
using UnityEngine;
using XFGameFramework;

public class ElementController : Controller
{
    private MagicController MagicController => Module.LoadController<MagicController>();
    private ElementModel ElementModel => GetElementModel();
    private ElementModel GetElementModel()
    {
        var model = Module.GetModel<ElementModel>();
        if (model != null) return model;
        model = new ElementModel();
        Module.AddModel(model);
        return model;
    }

    public void GY()
    {
        var all = 0;
        foreach (var value in ElementModel.ElementDict.Values)
        {
            all += value;
        }
        Debug.Log(all);
        var im = all / 5;
        var re = all % 5;
        foreach (var key in ConfigConst.EleTypeSort)
        {
            ElementModel.ElementDict[key] = im;
        }
        if(re == 0)
        {
            //通知元素改变事件
            EventManager.TriggerEvent(EventConst.ElementStoreChange);
            return;
        }
        foreach (var eleType in ConfigConst.EleTypeSort)
        {
            AddElement(eleType, 1);
            re -= 1;
            if(re == 0)
            {
                return;
            }
        }
        
    }

    public void InitElementModel()
    {
        ElementModel.ElementDict.Clear();
    }

    public int GetMagicElementCount(ElementType elementType)
    {
        return ElementModel.ElementDict.GetValueOrDefault(elementType);
    }

    public bool CheckMagicCanRelease(List<Element> elements)
    {
        var canRelease = true;
        foreach (var element in elements)
        {
            if (ElementModel.ElementDict[element.type] >= element.count) continue;
            canRelease = false;
            break;
        }
        return canRelease;
    }

    public bool CheckMagicCanRelease(int magicID)
    {
        var info = MagicController.GetMagicInfo(magicID);
        return info != null && CheckMagicCanRelease(info.dissipativeElements);
    }

    internal void ApplyMagicElements(MagicSkillData skill)
    {
        var inventory = ElementModel.ElementDict;
        foreach (var element in skill.dissipativeElements)
            inventory[element.type] -= element.count;
        foreach (var element in skill.generateElements)
            inventory[element.type] += element.count;

        EventManager.TriggerEvent(EventConst.ElementStoreChange);
    }

    public void InitElements(int count)
    {
        ElementModel.ElementDict.Clear();
        ElementModel.ElementDict.Add(ElementType.Metal,count);
        ElementModel.ElementDict.Add(ElementType.Wood, count);
        ElementModel.ElementDict.Add(ElementType.Water, count);
        ElementModel.ElementDict.Add(ElementType.Fire, count);
        ElementModel.ElementDict.Add(ElementType.Earth, count);
    }

    public void AddElement(ElementType elementType,int count)
    {
        ElementModel.ElementDict[elementType] += count;
        //通知元素改变事件
        EventManager.TriggerEvent(EventConst.ElementStoreChange);
    }

}
