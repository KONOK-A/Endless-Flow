using System.Collections.Generic;
using XFGameFramework;

public class ElementController : Controller
{
    private Dictionary<ElementType, int> Inventory => Module.GetModel<ElementModel>().ElementDict;

    public void InitElements(int count)
    {
        var inventory = Inventory;
        inventory.Clear();
        foreach (var type in ConfigConst.EleTypeSort)
            inventory.Add(type, count);
    }

    internal void Redistribute()
    {
        var inventory = Inventory;
        var order = ConfigConst.EleTypeSort;
        int total = 0;
        foreach (int amount in inventory.Values)
            total += amount;
        int share = total / order.Count;
        int remainder = total % order.Count;
        for (int i = 0; i < order.Count; i++)
            inventory[order[i]] = share + (i < remainder ? 1 : 0);
        EventManager.TriggerEvent(EventConst.ElementStoreChange);
    }

    public int GetMagicElementCount(ElementType type) => Inventory.GetValueOrDefault(type);

    public bool CheckMagicCanRelease(List<Element> costs)
    {
        var inventory = Inventory;
        foreach (var cost in costs)
            if (inventory[cost.type] < cost.count)
                return false;
        return true;
    }

    public bool CheckMagicCanRelease(int magicID)
    {
        var info = Module.LoadController<MagicController>().GetMagicInfo(magicID);
        return info != null && CheckMagicCanRelease(info.dissipativeElements);
    }

    internal void ApplyMagicElements(MagicSkillData skill)
    {
        var inventory = Inventory;
        foreach (var element in skill.dissipativeElements)
            inventory[element.type] -= element.count;
        foreach (var element in skill.generateElements)
            inventory[element.type] += element.count;
        EventManager.TriggerEvent(EventConst.ElementStoreChange);
    }

    public void AddElement(ElementType type, int count)
    {
        Inventory[type] += count;
        EventManager.TriggerEvent(EventConst.ElementStoreChange);
    }
}
