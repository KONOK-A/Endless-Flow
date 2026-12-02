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
    private float _cooldownTimer;
    private bool _isGying;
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
        if (_isGying)
        {
            _cooldownTimer -= Time.deltaTime;
            gyButtonImage.fillAmount = _cooldownTimer / cooldown;
            if (_cooldownTimer <= 0)
            {
                gyButtonImage.fillAmount = 1;
                gyButtonImage.color = Color.white;
                gyButton.interactable = true;
                _cooldownTimer = 0;
                _isGying = false;
            }
        }
        if (Input.GetKeyDown(KeyCode.E) && Time.timeScale != 0)
        {
            if(_isGying) return;
            GyStart();
        }
    }

    private void OnDisable()
    {
        EventManager.RemoveEvent(EventConst.ElementStoreChange, UpdateView);
        gyButtonImage.fillAmount = 1;
        gyButtonImage.color = Color.white;
        gyButton.interactable = true;
    }

    public void GyStart()
    {
        if (_isGying || !Module.LoadController<GameController>().CanOperateBattle)
            return;
        _isGying = true;
        gyButton.interactable = false;
        _cooldownTimer = cooldown;//冷却开始
        gyButtonImage.fillAmount = 1;
        gyButtonImage.color = new Color(0.2f,0.2f,0.2f,1);
        Module.LoadController<ElementController>().GY();
        Module.LoadController<AudioController>().PlaySound(AduioConst.归元);
    }

    internal void UpdateView()
    {
        if (Module == null)
            return;

        foreach (var binding in elementTexts)
        {
            if (binding.text != null)
                binding.text.text = ElementController.GetMagicElementCount(binding.element).ToString();
        }
    }
    
    
}
