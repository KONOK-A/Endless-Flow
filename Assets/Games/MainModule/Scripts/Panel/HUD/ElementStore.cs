using System;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using UnityEngine.UI;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class ElementStore : MonoBehaviour
{
    public Button gyButton;
    public Image gyButtonImage;
    public float cooldown;
    [SerializeField] private ElementTextBinding[] elementTexts = Array.Empty<ElementTextBinding>();
    public Module Module { get; set; }
    private ElementController ElementController => Module.LoadController<ElementController>();

    private void OnEnable()
    {
        EventManager.AddEvent(EventConst.ElementStoreChange, UpdateView);
        UpdateView();
    }

    private void Update()
    {
        if (Module == null) return;
        UpdateCooldown();
        if (Input.GetKeyDown(KeyCode.E))
            GyStart();
    }

    private void OnDisable()
    {
        EventManager.RemoveEvent(EventConst.ElementStoreChange, UpdateView);
    }

    public void GyStart()
    {
        if (Module == null || !ElementController.TryRedistribute(cooldown))
            return;
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.归元);
    }

    internal void UpdateView()
    {
        if (Module == null)
            return;

        UpdateCooldown();
        foreach (var binding in elementTexts)
        {
            if (binding.text != null)
                binding.text.text = ElementController.GetMagicElementCount(binding.element).ToString();
        }
    }

    private void UpdateCooldown()
    {
        var remaining = ElementController.RedistributionRemaining;
        bool busy = remaining > 0;
        gyButton.interactable = !busy && Module.LoadController<GameController>().CanOperateBattle;
        gyButtonImage.fillAmount = busy ? remaining / cooldown : 1f;
        gyButtonImage.color = busy ? new Color(0.2f, 0.2f, 0.2f, 1f) : Color.white;
    }
    
    
}
