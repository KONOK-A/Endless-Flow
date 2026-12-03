using System;
using System.Collections.Generic;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.UI.ToastPanel;
using UnityEngine;
using UnityEngine.UI;
using XFGameFramework;
using Input = UnityEngine.Input;

public class MagicCircle : MonoBehaviour
{
    public Button releaseButton;
    [SerializeField] private ElementTextBinding[] costTexts = Array.Empty<ElementTextBinding>();
    [SerializeField] private ElementTextBinding[] gainTexts = Array.Empty<ElementTextBinding>();
    private int _currentSkillId;
    private MagicSkillData _magicInfo;
    private Text _castHint;
    private double _checkAt;
    internal int SelectedSkillId => _currentSkillId;
    public Module Module { get; set; }
    private MagicController MagicController => Module.LoadController<MagicController>();

    private void OnEnable()
    {
        EventManager.AddEvent<int>(EventConst.SelectMagic, OnSelectMagic);
        EventManager.AddEvent(EventConst.ElementStoreChange, RefreshReadiness);
    }

    private void OnDisable()
    {
        EventManager.RemoveEvent<int>(EventConst.SelectMagic, OnSelectMagic);
        EventManager.RemoveEvent(EventConst.ElementStoreChange, RefreshReadiness);
    }

    internal void ResetSelection()
    {
        _currentSkillId = 0;
        _magicInfo = null;
        UpdateTexts(costTexts, null);
        UpdateTexts(gainTexts, null);
        RefreshReadiness();
    }

    private void Update()
    {
        if (Time.unscaledTimeAsDouble >= _checkAt)
        {
            _checkAt = Time.unscaledTimeAsDouble + 0.08;
            RefreshReadiness();
        }
        if (Input.GetKeyDown(KeyCode.Q) && Time.timeScale != 0)
        {
            ReleaseMagic();
        }
    }


    private void OnSelectMagic(int id)
    {
        _currentSkillId = id;
        _magicInfo = MagicController.GetMagicInfo(_currentSkillId);
        UpdateView();
        RefreshReadiness();
    }

    private void RefreshReadiness()
    {
        if (Module == null) return;
        var tower = Module.GetView<MagicTower>();
        string error = _magicInfo == null ? "选择法术" : tower ? tower.GetCastAvailability(_currentSkillId) : "暂不可施法";
        bool ready = error == null;
        releaseButton.interactable = ready;
        if (!_castHint && costTexts.Length > 0 && costTexts[0].text)
        {
            var hint = new GameObject("Cast status", typeof(RectTransform));
            var rect = (RectTransform)hint.transform;
            rect.SetParent(transform, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.07f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(520f, 52f);
            _castHint = hint.AddComponent<Text>();
            _castHint.font = costTexts[0].text.font;
            _castHint.fontSize = 33;
            _castHint.alignment = TextAnchor.MiddleCenter;
            _castHint.raycastTarget = false;
            var outline = hint.AddComponent<Outline>();
            outline.effectColor = new Color(0.93f, 0.88f, 0.73f, 0.95f);
            outline.effectDistance = new Vector2(1.4f, -1.4f);
        }
        if (_castHint)
        {
            _castHint.text = ready ? "可施术 · Q" : error;
            _castHint.color = ready ? new Color(0.17f, 0.30f, 0.23f) : new Color(0.49f, 0.23f, 0.16f);
        }
    }

    private void UpdateView()
    {
        UpdateTexts(costTexts, _magicInfo?.dissipativeElements);
        UpdateTexts(gainTexts, _magicInfo?.generateElements);
    }

    private static void UpdateTexts(ElementTextBinding[] bindings, List<Element> amounts)
    {
        foreach (var binding in bindings)
        {
            if (binding.text == null)
                continue;

            var amount = amounts?.FindLast(element => element.type == binding.element);
            binding.text.text = amount == null ? string.Empty : amount.count.ToString();
        }
    }

    public void ReleaseMagic()
    {
        if (!Module.LoadController<GameController>().CanOperateBattle)
            return;

        var tower = Module.GetView<MagicTower>();
        var error = tower != null ? tower.TryCastMagic(_currentSkillId) : "当前不能施法。";
        if (error != null)
        {
            var toast = Module.GetView<ToastPanel>() ?? PanelLoadRecovery.TryOpen<ToastPanel>(Module);
            if (toast) toast.SetView(error);
        }
        RefreshReadiness();
    }
}
