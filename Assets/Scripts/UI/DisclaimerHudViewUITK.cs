using System;
using System.Collections;
using System.Collections.Generic;
using Game.UI.Hud;
using UnityEngine;
using UnityEngine.UIElements;
using PrimeTween;

namespace Kukumberman.Polyoshapes.UI
{
    public sealed class DisclaimerHudViewUITK
        : BaseHudWithModelUITK<DisclaimerHudModel>,
            IDisclaimerHudView
    {
        private const float kOpacityStepWait = 0.5f;

        public event Action OnCompleted;

        public float Duration
        {
            set => _duration = value;
        }

        private float _duration;

        private VisualElement _imageMonkey;
        private Label _labelTitle;
        private Label _labelQuote;
        private Button _btnComplete;

        private List<VisualElement> _elementsToHide;

        private UIDocument _document;
        private Coroutine _coroutine;

        private Tween _tweenMonkey;

        protected override void OnEnable()
        {
            _imageMonkey = this.Q<VisualElement>("ve-monkey");
            _labelTitle = this.Q<Label>("label-title");
            _labelQuote = this.Q<Label>("label-quote");
            _btnComplete = this.Q<Button>("btn-complete");

            Debug.Assert(_imageMonkey != null);
            Debug.Assert(_labelTitle != null);
            Debug.Assert(_labelQuote != null);
            Debug.Assert(_btnComplete != null);

            _btnComplete.clicked += BtnComplete_clicked;

            _elementsToHide = new List<VisualElement>()
            {
                _imageMonkey,
                _labelTitle,
                _labelQuote,
                _btnComplete,
            };

            foreach (var element in _elementsToHide)
            {
                element.style.opacity = 0;
                element.AddToClassList("disclaimer-animated-opacity");
            }

            _document = UnityEngine.Object.FindAnyObjectByType<UIDocument>();

            _coroutine = _document.StartCoroutine(MyCoroutineToFullOpacity());

            var maxAngle = 10;

            _tweenMonkey = Tween.Custom(
                -maxAngle,
                maxAngle,
                new TweenSettings()
                {
                    duration = 1f,
                    ease = Ease.InOutQuad,
                    cycles = -1,
                    cycleMode = CycleMode.Yoyo,
                },
                (value) =>
                {
                    _imageMonkey.style.rotate = new StyleRotate(
                        new Rotate(new Angle(value, AngleUnit.Degree))
                    );
                }
            );

            PolyoshapesUI.RegisterSoundClassNamesForElement(_btnComplete);

            VisualElementAudioUtility.RegisterSoundOnClickEvent(_btnComplete);
            VisualElementAudioUtility.RegisterSoundOnMouseEnterEvent(_btnComplete);
        }

        protected override void OnDisable()
        {
            VisualElementAudioUtility.UnregisterSoundOnClickEvent(_btnComplete);
            VisualElementAudioUtility.UnregisterSoundOnMouseEnterEvent(_btnComplete);

            if (_tweenMonkey.isAlive)
            {
                _tweenMonkey.Stop();
            }

            if (_coroutine != null)
            {
                _document.StopCoroutine(_coroutine);
                _coroutine = null;
            }

            _btnComplete.clicked -= BtnComplete_clicked;

            _imageMonkey = null;
            _labelTitle = null;
            _labelQuote = null;
            _btnComplete = null;
        }

        protected override void OnModelChanged(DisclaimerHudModel model)
        {
            _labelTitle.text = model.DisclaimerTitle;
            _labelQuote.text = model.DisclaimerText;
        }

        private void BtnComplete_clicked()
        {
            OnCompleted.SafeInvoke();

            //_coroutine = _document.StartCoroutine(MyCoroutineToZeroOpacity());
        }

        private IEnumerator MyCoroutineToFullOpacity()
        {
            const float fullOpacity = 1f;

            var wait = new WaitForSeconds(kOpacityStepWait);

            var lengthExceptLast = _elementsToHide.Count - 1;

            var lastElement = _elementsToHide[lengthExceptLast];
            lastElement.visible = false;

            for (int i = 0; i < lengthExceptLast; i++)
            {
                yield return wait;

                var element = _elementsToHide[i];
                element.style.opacity = fullOpacity;
            }

            yield return new WaitForSeconds(_duration);

            lastElement.visible = true;
            lastElement.style.opacity = fullOpacity;
        }

        private IEnumerator MyCoroutineToZeroOpacity()
        {
            var wait = new WaitForSeconds(kOpacityStepWait * 0.5f);

            for (int i = _elementsToHide.Count - 1; i >= 0; i--)
            {
                var element = _elementsToHide[i];
                element.style.opacity = 0;

                yield return wait;
            }

            OnCompleted.SafeInvoke();
        }
    }
}
