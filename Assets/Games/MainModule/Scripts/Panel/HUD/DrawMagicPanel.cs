using System;
using System.Collections.Generic;
using UnityEngine;
using XFGameFramework;

public class DrawMagicPanel : Panel
{
    private static int counter;
    public Transform drawMagicItemRoot;
    protected override void OnEnable()
    {
        transform.SetAsLastSibling();
        base.OnEnable();
        counter += 1;
        Time.timeScale = 0;
        
    }
    

    protected override void OnDisable()
    {
        counter -= 1;
        if (counter == 0)
        {
            Time.timeScale = 1;
        }
        if(this.IsDestroy()) return;
        transform.SetAsFirstSibling();
        base.OnDisable();

    }

    public void Update()
    {
        Time.timeScale = 0;
    }

    public DrawMagicPanel SetDrawMagics(List<int> drawMagics)
    {
        foreach (Transform child in drawMagicItemRoot)
            Destroy(child.gameObject);
        foreach (var id in drawMagics)
        {
            var item = Module.LoadPanel<DrawMagicItem>("DrawMagicItem", UIType.UI, null, id);
            item.transform.SetParent(drawMagicItemRoot);
        }
        return this;
    }
    
    
}
