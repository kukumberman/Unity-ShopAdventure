using Core;
using UnityEngine.UIElements;

public sealed class CreditsItemVisualElementModel : Observable
{
    public string Position;
    public string Name;
}

public sealed class CreditsItemVisualElement : VisualElementWithModel<CreditsItemVisualElementModel>
{
    public new class UxmlFactory : UxmlFactory<CreditsItemVisualElement, UxmlTraits> { }

    private Label _labelPosition;
    private Label _labelName;

    protected override void OnApplyModel(CreditsItemVisualElementModel model)
    {
        _labelPosition = this.Q<Label>("label-position");
        _labelName = this.Q<Label>("label-name");
    }

    protected override void OnModelChanged(CreditsItemVisualElementModel model)
    {
        _labelPosition.text = model.Position;
        _labelName.text = model.Name;
    }
}
