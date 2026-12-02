using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XFGameFramework;

public class DrawMagicPanel : Panel
{
    private readonly List<DrawMagicItem> _cards = new();
    private Func<int, bool> _onChosen;
    private Text _chooseHint;
    public Transform drawMagicItemRoot;

    protected override void OnEnable()
    {
        transform.SetAsLastSibling();
        base.OnEnable();
    }

    protected override void OnDisable()
    {
        if (!this.IsDestroy())
            transform.SetAsFirstSibling();
        base.OnDisable();

    }

    internal bool TrySetDrawMagics(List<int> drawMagics, Func<int, bool> onChosen)
    {
        _onChosen = null;
        ClearCards();
        if (!drawMagicItemRoot || drawMagics.Count == 0)
            return false;
        foreach (var id in drawMagics)
        {
            var card = Module.LoadPanel<DrawMagicItem>("DrawMagicItem", UIType.UI, drawMagicItemRoot, id);
            if (!card || !card.isActiveAndEnabled) return false;
            _cards.Add(card);
        }
        if (!_chooseHint)
            AddChooseHint(_cards[0].lvText.font);
        _onChosen = onChosen;
        return true;
    }

    private void AddChooseHint(Font font)
    {
        _chooseHint = new GameObject("ChooseHint", typeof(RectTransform)).AddComponent<Text>();
        _chooseHint.transform.SetParent(transform, false);
        _chooseHint.rectTransform.anchoredPosition = new Vector2(0f, 440f);
        _chooseHint.rectTransform.sizeDelta = new Vector2(1000f, 56f);
        _chooseHint.font = font;
        _chooseHint.fontSize = 32;
        _chooseHint.alignment = TextAnchor.MiddleCenter;
        _chooseHint.text = "双击左键选择法术，或用方向键选择后按回车";
        _chooseHint.color = Color.white;
        _chooseHint.raycastTarget = false;
    }

    internal bool TryChoose(DrawMagicItem card, int skillId)
    {
        if (_onChosen == null || !isActiveAndEnabled || !_cards.Contains(card))
            return false;

        var onChosen = _onChosen;
        _onChosen = null;
        if (!onChosen(skillId))
        {
            if (isActiveAndEnabled && _cards.Contains(card))
                _onChosen = onChosen;
            return false;
        }

        ClearCards();
        return true;
    }

    public override void Close()
    {
        _onChosen = null;
        ClearCards();
        // A card whose OnLoaded threw is already parented, but was never returned to _cards.
        if (drawMagicItemRoot)
            foreach (var card in drawMagicItemRoot.GetComponentsInChildren<DrawMagicItem>())
                PanelLoadRecovery.Discard(card);
        base.Close();
    }

    private void ClearCards()
    {
        foreach (var card in _cards)
        {
            if (card != null)
                card.Close();
        }
        _cards.Clear();
    }
}
