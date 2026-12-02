using UnityEngine;
using XFGameFramework;

internal static class PanelLoadRecovery
{
    internal static T TryOpen<T>(Module module, UIType type = UIType.UI) where T : Panel
    {
        var existing = module.GetViews<T>();
        T panel = null;
        try
        {
            panel = module.LoadPanel<T>(type);
            if (panel && panel.isActiveAndEnabled)
                return panel;
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception);
        }

        if (panel)
            Discard(panel);
        else
            foreach (var added in module.GetViews<T>())
                if (!existing.Contains(added))
                    Discard(added);
        return null;
    }

    internal static void Discard(Panel panel)
    {
        if (!panel) return;
        panel.Close();
        if (!panel.gameObject.activeSelf) return;

        // XF registers the view before BeforeOnLoaded. If that hook threw, Close is
        // still a no-op. Let XF's Start finish the lifecycle, then OnDestroy unregisters it.
        // Detach failed children so recycling the parent cannot cancel their cleanup.
        var instance = panel.gameObject;
        instance.transform.SetParent(null, false);
        panel.enabled = true;
        TimerManager.DelayFrame(instance, () => Object.Destroy(instance));
    }
}
