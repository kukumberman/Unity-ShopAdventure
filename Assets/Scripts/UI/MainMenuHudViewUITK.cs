using System;
using System.Collections.Generic;
using Game.UI.Hud;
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

        private Button _btnPlay;

        private List<VisualElement> _gifElements = new();
        private HashSet<VisualElement> _activeGifElements = new();

        private UnityGifStorage _gifStorage;
        private UIDocument _document;

        protected override void OnEnable()
        {
            _btnPlay = this.Q<Button>("btn-play");

            Debug.Assert(_btnPlay != null);

            _btnPlay.clicked += BtnPlay_clicked;

            this.Query<VisualElement>(className: "gif-hoverable-anim").ToList(_gifElements);

            _gifStorage = UnityEngine.Object.FindObjectOfType<UnityGifStorage>();
            _document = UnityEngine.Object.FindObjectOfType<UIDocument>();

            for (int i = 0; i < _gifElements.Count; i++)
            {
                var element = _gifElements[i];
                element.RegisterCallback<MouseEnterEvent>(MouseEnterEventHandler);
                PlayGif(element);
            }
        }

        protected override void OnDisable()
        {
            _btnPlay.clicked -= BtnPlay_clicked;

            _btnPlay = null;
        }

        protected override void OnApplyModel(MainMenuHudModel model)
        {
            //
        }

        protected override void OnModelChanged(MainMenuHudModel model)
        {
            //
        }

        private void BtnPlay_clicked()
        {
            throw new NotImplementedException();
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
