using System.Collections.Generic;
using System.Linq;
using Games.MainModule.Scripts.Const;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XFGameFramework;

public class DrawMagicItem : Panel, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, ISubmitHandler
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
    private Selectable _selectable;
    private GameObject _previousSelection;
    private bool _ownsFocus;

    private MagicController MagicController => Module.LoadController<MagicController>();

    protected override void Awake()
    {
        base.Awake();
        _selectable = gameObject.AddComponent<Selectable>();
        var colors = _selectable.colors;
        colors.selectedColor = colors.pressedColor;
        _selectable.colors = colors;
    }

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
        SetCardNavigation();
    }

    private void SetCardNavigation()
    {
        var navigation = new Navigation { mode = Navigation.Mode.Explicit };
        for (var i = transform.GetSiblingIndex() - 1; i >= 0; i--)
        {
            if (!transform.parent.GetChild(i).TryGetComponent<DrawMagicItem>(out var previous) ||
                !previous.isActiveAndEnabled)
                continue;

            navigation.selectOnLeft = previous._selectable;
            var previousNavigation = previous._selectable.navigation;
            previousNavigation.selectOnRight = _selectable;
            previous._selectable.navigation = previousNavigation;
            break;
        }
        _selectable.navigation = navigation;

        var eventSystem = EventSystem.current;
        if (navigation.selectOnLeft == null && eventSystem != null &&
            GetComponentInParent<DrawMagicPanel>()?.IsTop() == true)
        {
            _ownsFocus = true;
            _previousSelection = eventSystem.currentSelectedGameObject;
            _selectable.Select();
        }
    }

    private void LateUpdate()
    {
        var eventSystem = EventSystem.current;
        if (_ownsFocus && eventSystem != null && eventSystem.currentSelectedGameObject == null &&
            GetComponentInParent<DrawMagicPanel>()?.IsTop() == true)
            _selectable.Select();
    }

    protected override void OnDisable()
    {
        var eventSystem = EventSystem.current;
        if (_ownsFocus && eventSystem != null)
        {
            var selection = eventSystem.currentSelectedGameObject;
            if (selection == null || selection.transform.parent == transform.parent)
                eventSystem.SetSelectedGameObject(_previousSelection != null && _previousSelection.activeInHierarchy
                    ? _previousSelection
                    : null);
        }

        _ownsFocus = false;
        _previousSelection = null;
        base.OnDisable();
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
        if (eventData.button == PointerEventData.InputButton.Left && eventData.clickCount == 2 &&
            GetComponentInParent<DrawMagicPanel>()?.TryChoose(this, _magicSkillID) == true)
            eventData.clickCount = 0;
    }

    public void OnSubmit(BaseEventData eventData)
    {
        var panel = GetComponentInParent<DrawMagicPanel>();
        if (panel != null && panel.IsTop() && panel.TryChoose(this, _magicSkillID))
            eventData.Use();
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
