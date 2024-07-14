using System.Collections.Generic;
using UnityEngine.UIElements;

public sealed class GenericButtonVisualElement : VisualElement
{
    public new class UxmlFactory : UxmlFactory<GenericButtonVisualElement, UxmlTraits> { }

    public new class UxmlTraits : VisualElement.UxmlTraits
    {
        private UxmlStringAttributeDescription _labelText =
            new() { name = "LabelText", defaultValue = "Label" };

        private UxmlStringAttributeDescription _iconClassName =
            new() { name = "IconClassName", defaultValue = "" };

        public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
        {
            base.Init(ve, bag, cc);

            var element = ve as GenericButtonVisualElement;

            element.LabelText = _labelText.GetValueFromBag(bag, cc);
            element.IconClassName = _iconClassName.GetValueFromBag(bag, cc);
        }
    }

    private Label _label;
    private VisualElement _icon;

    private string LabelText
    {
        get => _label.text;
        set => _label.text = value;
    }

    private string IconClassName
    {
        get => (_icon.GetClasses() as List<string>)[1];
        set => (_icon.GetClasses() as List<string>)[1] = value;
    }

    public GenericButtonVisualElement()
    {
        AddToClassList("generic-button");

        var outline = new VisualElement();
        outline.AddToClassList("generic-outline");

        _label = new Label();
        _label.AddToClassList("label-fredoka");
        _label.AddToClassList("generic-button-bottom-label");

        _icon = new VisualElement();
        _icon.AddToClassList("generic-button-icon");
        _icon.AddToClassList("<placeholder>");

        outline.Add(_icon);
        Add(outline);
        Add(_label);
    }
}
