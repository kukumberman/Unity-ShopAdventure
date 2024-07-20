using System;
using System.Collections.Generic;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kukumberman.Polyoshapes.UI
{
    public sealed class MainMenuHudViewUITK
        : BaseHudWithModelUITK<MainMenuHudModel>,
            IMainMenuHudView
    {
        public event Action OnPlayButtonClicked;
        public event Action OnCreditsButtonClicked;
        public event Action OnQuitButtonClicked;
        public event Action<int> OnLevelButtonClicked;
        public event Action OnPreviousPageClicked;
        public event Action OnNextPageClicked;
        public event Action OnBackButtonClicked;
        public event Action<int> OnMaterialButtonClicked;
        public event Action OnCreditsBackButtonClicked;

        private VisualElement _veMaterialCollection;
        private VisualElement _veMenuButtons;
        private Button _btnPlay;
        private Button _btnCredits;
        private Button _btnQuit;

        private VisualElement _veLevelSelection;
        private VisualElement _veLevelCollection;
        private Button _btnPreviousPage;
        private Button _btnNextPage;
        private Button _btnBack;
        private Label _labelPageNumber;

        private VisualElement _veCredits;
        private VisualElement _veCreditsCollection;
        private Button _btnCreditsBack;

        private List<LevelButtonVisualElement> _levelButtons = new();
        private List<LevelButtonVisualElement> _materialButtons = new();

        private List<VisualElement> _gifElements = new();
        private HashSet<VisualElement> _activeGifElements = new();

        private UnityGifStorage _gifStorage;
        private UIDocument _document;

        private VisualTreeAsset _uxmlLevelButton;
        private VisualTreeAsset _uxmlCreditsElement;

        protected override void OnEnable()
        {
            var resourceMap = Context.Current.Get<PolyoshapesStartBehaviour>().ResourceMap;

            _uxmlLevelButton = resourceMap["UXMLTemplate_LevelButton"] as VisualTreeAsset;
            _uxmlCreditsElement = resourceMap["UXMLTemplate_CreditsElement"] as VisualTreeAsset;

            _veMaterialCollection = this.Q<VisualElement>("ve-material-collection");
            _veMenuButtons = this.Q<VisualElement>("ve-menu-buttons");
            _btnPlay = this.Q<Button>("btn-play");
            _btnCredits = this.Q<Button>("btn-credits");
            _btnQuit = this.Q<Button>("btn-quit");

            _veLevelSelection = this.Q<VisualElement>("ve-level-selection");
            _veLevelCollection = this.Q<VisualElement>("ve-collection");
            _btnPreviousPage = this.Q<Button>("btn-page-prev");
            _btnNextPage = this.Q<Button>("btn-page-next");
            _btnBack = this.Q<Button>("btn-back");
            _labelPageNumber = this.Q<Label>("label-page-number");

            _veCredits = this.Q<VisualElement>("ve-credits");
            _veCreditsCollection = this.Q<VisualElement>("ve-credits-collection");
            _btnCreditsBack = this.Q<Button>("btn-credits-back");

            Debug.Assert(_veMaterialCollection != null);
            Debug.Assert(_veMenuButtons != null);
            Debug.Assert(_btnPlay != null);
            Debug.Assert(_btnCredits != null);
            Debug.Assert(_btnQuit != null);

            Debug.Assert(_veLevelSelection != null);
            Debug.Assert(_veLevelCollection != null);
            Debug.Assert(_btnPreviousPage != null);
            Debug.Assert(_btnNextPage != null);
            Debug.Assert(_btnBack != null);
            Debug.Assert(_labelPageNumber != null);

            Debug.Assert(_veCredits != null);
            Debug.Assert(_veCreditsCollection != null);
            Debug.Assert(_btnCreditsBack != null);

            _btnPlay.clicked += BtnPlay_clicked;
            _btnCredits.clicked += BtnCredits_clicked;
            _btnQuit.clicked += BtnQuit_clicked;

            _btnPreviousPage.clicked += BtnPreviousPage_clicked;
            _btnNextPage.clicked += BtnNextPage_clicked;
            _btnBack.clicked += BtnBack_clicked;

            _btnCreditsBack.clicked += BtnCreditsBack_clicked;

            this.Query<VisualElement>(className: "gif-hoverable-anim").ToList(_gifElements);

            _gifStorage = UnityEngine.Object.FindObjectOfType<UnityGifStorage>();
            _document = UnityEngine.Object.FindObjectOfType<UIDocument>();

            for (int i = 0; i < _gifElements.Count; i++)
            {
                var element = _gifElements[i];
                element.RegisterCallback<MouseEnterEvent>(MouseEnterEventHandler);
                PlayGif(element);
            }

            PolyoshapesUI.RegisterSoundClassNamesForElements(
                _btnPlay,
                _btnCredits,
                _btnQuit,
                _btnPreviousPage,
                _btnNextPage,
                _btnBack,
                _btnCreditsBack
            );
        }

        protected override void OnDisable()
        {
            VisualElementAudioUtility.RootUnregisterSoundOnClickEvent(this);
            VisualElementAudioUtility.RootUnregisterSoundOnMouseEnterEvent(this);

            _btnPlay.clicked -= BtnPlay_clicked;
            _btnCredits.clicked -= BtnCredits_clicked;
            _btnQuit.clicked -= BtnQuit_clicked;

            _btnPreviousPage.clicked -= BtnPreviousPage_clicked;
            _btnNextPage.clicked -= BtnNextPage_clicked;
            _btnBack.clicked -= BtnBack_clicked;

            _btnCreditsBack.clicked -= BtnCreditsBack_clicked;

            _veMaterialCollection = null;
            _veMenuButtons = null;
            _btnPlay = null;
            _btnCredits = null;
            _btnQuit = null;

            _veLevelSelection = null;
            _veLevelCollection = null;
            _btnPreviousPage = null;
            _btnNextPage = null;
            _btnBack = null;
            _labelPageNumber = null;

            _veCredits = null;
            _veCreditsCollection = null;
            _btnCreditsBack = null;
        }

        protected override void OnApplyModel(MainMenuHudModel model)
        {
            var gridX = model.LevelsPerRow;
            var gridY = model.LevelsPerPage / model.LevelsPerRow;

            var cellSize = 125f;

            _veLevelCollection.style.width = gridX * cellSize;
            _veLevelCollection.style.height = gridY * cellSize;

            _veLevelCollection.Clear();

            for (int i = 0; i < model.LevelButtonModels.Length; i++)
            {
                var levelButton = _uxmlLevelButton.Instantiate()[0] as LevelButtonVisualElement;
                levelButton.AddToClassList("size-v1");

                levelButton.RegisterCallback<ClickEvent>(ClickEventHandler);

                levelButton.Model = model.LevelButtonModels[i];

                _veLevelCollection.Add(levelButton);
                _levelButtons.Add(levelButton);

                PolyoshapesUI.RegisterSoundClassNamesForElement(levelButton);
            }

            _veMaterialCollection.Clear();

            for (int i = 0; i < model.MaterialsCount; i++)
            {
                var materialButton = _uxmlLevelButton.Instantiate()[0] as LevelButtonVisualElement;
                materialButton.AddToClassList("size-v2");

                materialButton.RegisterCallback<ClickEvent>(MaterialButtonClickEventHandler);

                materialButton.Model = new LevelButtonVisualElementModel
                {
                    CurrentState = LevelButtonVisualElementModel.State.Default,
                    LevelIndex = i,
                };

                _veMaterialCollection.Add(materialButton);
                _materialButtons.Add(materialButton);

                PolyoshapesUI.RegisterSoundClassNamesForElement(materialButton);
            }

            _veCreditsCollection.Clear();

            for (int i = 0; i < model.CreditsElementModels.Length; i++)
            {
                var element = _uxmlCreditsElement.Instantiate()[0] as CreditsItemVisualElement;
                element.Model = model.CreditsElementModels[i];
                _veCreditsCollection.Add(element);
            }

            VisualElementAudioUtility.RootRegisterSoundOnClickEvent(this);
            VisualElementAudioUtility.RootRegisterSoundOnMouseEnterEvent(this);
        }

        protected override void OnModelChanged(MainMenuHudModel model)
        {
            _veMenuButtons.EnableInClassList(
                "hidden",
                model.CurrentState != MainMenuHudModel.State.Menu
            );
            _veLevelSelection.EnableInClassList(
                "hidden",
                model.CurrentState != MainMenuHudModel.State.LevelSelection
            );

            _veMaterialCollection.style.display =
                model.CurrentState == MainMenuHudModel.State.Credits
                    ? DisplayStyle.None
                    : DisplayStyle.Flex;

            _veCredits.style.display =
                model.CurrentState == MainMenuHudModel.State.Credits
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;

            _labelPageNumber.text = string.Format("{0}/{1}", model.PageIndex + 1, model.PageCount);

            var hasPreviousPage = model.PageIndex > 0;
            var hasNextPage = model.PageIndex < (model.PageCount - 1);

            _btnPreviousPage.SetEnabled(hasPreviousPage);
            _btnNextPage.SetEnabled(hasNextPage);

            _btnPreviousPage.pickingMode = hasPreviousPage
                ? PickingMode.Position
                : PickingMode.Ignore;
            _btnNextPage.pickingMode = hasNextPage ? PickingMode.Position : PickingMode.Ignore;

            for (int i = 0; i < _materialButtons.Count; i++)
            {
                var materialButton = _materialButtons[i];

                var newState =
                    i == model.MaterialIndex
                        ? LevelButtonVisualElementModel.State.Completed
                        : LevelButtonVisualElementModel.State.Default;

                if (materialButton.Model.CurrentState != newState)
                {
                    materialButton.Model.CurrentState = newState;
                    materialButton.Model.SetChanged();
                }
            }
        }

        private void BtnPlay_clicked()
        {
            OnPlayButtonClicked.SafeInvoke();
        }

        private void BtnCredits_clicked()
        {
            OnCreditsButtonClicked.SafeInvoke();
        }

        private void BtnQuit_clicked()
        {
            OnQuitButtonClicked.SafeInvoke();
        }

        private void BtnPreviousPage_clicked()
        {
            OnPreviousPageClicked.SafeInvoke();
        }

        private void BtnNextPage_clicked()
        {
            OnNextPageClicked.SafeInvoke();
        }

        private void BtnBack_clicked()
        {
            OnBackButtonClicked.SafeInvoke();
        }

        private void BtnCreditsBack_clicked()
        {
            OnCreditsBackButtonClicked.SafeInvoke();
        }

        private void MaterialButtonClickEventHandler(ClickEvent evt)
        {
            var element = evt.currentTarget as LevelButtonVisualElement;

            var materialIndex = element.Model.LevelIndex;

            OnMaterialButtonClicked.SafeInvoke(materialIndex);
        }

        private void ClickEventHandler(ClickEvent evt)
        {
            var element = evt.currentTarget as LevelButtonVisualElement;

            var levelIndex = element.Model.LevelIndex;

            OnLevelButtonClicked.SafeInvoke(levelIndex);
        }

        private void MouseEnterEventHandler(MouseEnterEvent evt)
        {
            var element = evt.target as VisualElement;

            PlayGif(element);
        }

        private void PlayGif(VisualElement element)
        {
            if (_activeGifElements.Contains(element))
            {
                return;
            }

            _activeGifElements.Add(element);

            var gif = _gifStorage.GetByName(element.name);

            var routine = UnityGifUtility.Play(gif, OnGifFrame(element), OnGifComplete(element));

            _gifStorage.StartCoroutine(routine);
        }

        private Action<Sprite> OnGifFrame(VisualElement element)
        {
            return (sprite) =>
            {
                element.style.backgroundImage = Background.FromSprite(sprite);
            };
        }

        private Action OnGifComplete(VisualElement element)
        {
            return () =>
            {
                var removed = _activeGifElements.Remove(element);
                Debug.Assert(removed);

                var mousePosition = Input.mousePosition;
                var screenSize = new Vector2(Screen.width, Screen.height);

                var mousePosition01 = new Vector2(
                    Mathf.InverseLerp(0f, screenSize.x, mousePosition.x),
                    Mathf.InverseLerp(0f, screenSize.y, mousePosition.y)
                );

                var uiScreenSize = _document.rootVisualElement.worldBound.size;
                var uiMousePosition = new Vector2(
                    Mathf.Lerp(0f, uiScreenSize.x, mousePosition01.x),
                    Mathf.Lerp(0f, uiScreenSize.y, 1f - mousePosition01.y)
                );

                if (element.worldBound.Contains(uiMousePosition))
                {
                    PlayGif(element);
                }
            };
        }
    }
}
