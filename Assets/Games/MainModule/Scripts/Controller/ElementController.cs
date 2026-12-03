using System.Collections.Generic;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework;

public class ElementController : Controller
{
    private Dictionary<ElementType, int> Inventory => Module.GetModel<ElementModel>().ElementDict;
    private double _redistributionReadyAt;

    public void InitElements(int count)
    {
        var inventory = Inventory;
        inventory.Clear();
        foreach (var type in ConfigConst.EleTypeSort)
            inventory.Add(type, count);
    }

    internal void ResetRedistribution() => _redistributionReadyAt = 0;

    internal float RedistributionRemaining => (float)System.Math.Max(0, _redistributionReadyAt - Time.timeAsDouble);

    internal bool TryRedistribute(float cooldown)
    {
        if (RedistributionRemaining > 0 || !Module.LoadController<GameController>().CanOperateBattle)
            return false;

        _redistributionReadyAt = Time.timeAsDouble + cooldown;
        Redistribute();
        return true;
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
        NotifyInventoryChanged();
    }

    public int GetMagicElementCount(ElementType type) => Inventory.GetValueOrDefault(type);

    public bool CheckMagicCanRelease(List<Element> costs)
    {
        var inventory = Inventory;
        foreach (var cost in costs)
            if (inventory.GetValueOrDefault(cost.type) < cost.count)
                return false;
        return true;
    }

    public bool CheckMagicCanRelease(int magicID)
    {
        var info = Module.LoadController<MagicController>().GetMagicInfo(magicID);
        return info != null && CheckMagicCanRelease(info.dissipativeElements);
    }

    internal bool CanPay(SpellCast cast)
    {
        var inventory = Inventory;
        foreach (var cost in cast.Costs)
            if (inventory.GetValueOrDefault(cost.Type) < cost.Count)
                return false;
        return true;
    }

    internal int ApplyMagicElements(SpellCast cast)
    {
        var inventory = Inventory;
        int spent = 0;
        foreach (var element in cast.Costs)
        {
            inventory[element.Type] -= element.Count;
            spent += element.Count;
        }
        foreach (var element in cast.Gains)
            inventory[element.Type] += element.Count;
        return spent;
    }

    internal void NotifyInventoryChanged()
    {
        try
        {
            EventManager.TriggerEvent(EventConst.ElementStoreChange);
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    public void AddElement(ElementType type, int count)
    {
        Inventory[type] += count;
        NotifyInventoryChanged();
    }
}
