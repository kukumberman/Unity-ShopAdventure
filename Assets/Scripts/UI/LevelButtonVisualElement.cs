using Core;
using UnityEngine.UIElements;

public sealed class LevelButtonVisualElementModel : Observable
{
    public enum State
    {
        Default,
        Completed,
        Locked,
    }

    public State CurrentState;
    public int LevelIndex;
}

public sealed class LevelButtonVisualElement : VisualElementWithModel<LevelButtonVisualElementModel>
{
    public new class UxmlFactory : UxmlFactory<LevelButtonVisualElement, UxmlTraits> { }

    private Label _labelLevelNumber;
    private VisualElement _veIconLocked;
    private VisualElement _veIconCompleted;

    protected override void OnApplyModel(LevelButtonVisualElementModel model)
    {
        _labelLevelNumber = this.Q<Label>();
        _veIconLocked = this.Q<VisualElement>("ve-img-locked");
        _veIconCompleted = this.Q<VisualElement>("ve-img-completed");
    }

    protected override void OnModelChanged(LevelButtonVisualElementModel model)
    {
        var locked = model.CurrentState == LevelButtonVisualElementModel.State.Locked;
        var completed = model.CurrentState == LevelButtonVisualElementModel.State.Completed;

        EnableInClassList("not-locked", !locked);

        _labelLevelNumber.text = $"{model.LevelIndex + 1}";
        _labelLevelNumber.style.display = locked ? DisplayStyle.None : DisplayStyle.Flex;
        _veIconLocked.style.display = locked ? DisplayStyle.Flex : DisplayStyle.None;
        _veIconCompleted.style.display = completed ? DisplayStyle.Flex : DisplayStyle.None;

        pickingMode = locked ? PickingMode.Ignore : PickingMode.Position;
        VisualElementUtility.TraverseChildren(this, UpdateChildrenPickingMode);
    }

    private void UpdateChildrenPickingMode(VisualElement children)
    {
        children.pickingMode = pickingMode;
    }
}
