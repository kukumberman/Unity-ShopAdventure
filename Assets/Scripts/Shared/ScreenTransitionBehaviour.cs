using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using PrimeTween;

public sealed class ScreenTransitionBehaviour : MonoBehaviour
{
    [Range(0, 1)]
    [SerializeField]
    private float _resolutionMultiplier;

    [SerializeField]
    private float _durationInSeconds;

    [SerializeField]
    private float _endDelayInSeconds;

    [SerializeField]
    private Texture2D[] _textures;

    [SerializeField]
    private Material _material;

    [SerializeField]
    private Camera _camera;

    [SerializeField]
    private MeshRenderer _quad;

    [SerializeField]
    private RawImage _rawImage;

    [SerializeField]
    private UIDocument _document;

    private VisualElement _visualElement;

    private Vector2Int _screenSize;

    private RenderTexture _renderTexture;

    private Material _dynamicMaterial;
    private Action _onComplete;

    private int _currentTextureIndex;

    private TweenSettings _tweenSettings = new TweenSettings()
    {
        duration = 0f,
        cycles = 1,
        ease = Ease.Linear,
        startDelay = 0f,
        endDelay = 0f,
    };

    private void Awake()
    {
        _camera.orthographic = true;

        _camera.enabled = true;
        _camera.gameObject.SetActive(true);

        if (_rawImage != null)
        {
            _rawImage.enabled = true;
            _rawImage.gameObject.SetActive(true);

            _rawImage.canvas.enabled = true;
            _rawImage.canvas.gameObject.SetActive(true);
        }

        if (_document != null)
        {
            var styleValue = new StyleLength(new Length(100, LengthUnit.Percent));
            _visualElement = new VisualElement();
            _visualElement.style.width = styleValue;
            _visualElement.style.height = styleValue;
            _document.rootVisualElement.Add(_visualElement);
        }

        SetupSize();
        OnResolutionChanged();

        _dynamicMaterial = new Material(_material);
        _quad.sharedMaterial = _dynamicMaterial;
        SetPercentage(0);

        BlockMouseInput(false);
    }

    private void OnDestroy()
    {
        if (_renderTexture != null)
        {
            Destroy(_renderTexture);
            _renderTexture = null;
        }

        if (_dynamicMaterial != null)
        {
            Destroy(_dynamicMaterial);
            _dynamicMaterial = null;
        }
    }

    private void Update()
    {
        if (_screenSize.x != Screen.width || _screenSize.y != Screen.height)
        {
            SetupSize();
            OnResolutionChanged();
        }
    }

    public void SetNextTexture()
    {
        var texture = _textures[_currentTextureIndex % _textures.Length];
        _dynamicMaterial.SetTexture("_TransitionMap", texture);

        _currentTextureIndex += 1;
    }

    public void ToOpaqueImmediately()
    {
        BlockMouseInput(true);

        SetPercentage(1f);
    }

    public void ToTransparentImmediately()
    {
        BlockMouseInput(false);

        SetPercentage(0f);
    }

    public void ToOpaque(Action onComplete)
    {
        _tweenSettings.endDelay = _endDelayInSeconds;

        _quad.gameObject.SetActive(true);
        BlockMouseInput(true);

        _onComplete = onComplete;

        DoTransition(0f, 1f, OnCompleteToOpaque);
    }

    public void ToTransparent(Action onComplete)
    {
        _tweenSettings.endDelay = 0f;

        _onComplete = onComplete;

        DoTransition(1f, 0f, OnCompleteToTransparent);
    }

    public Task ToOpaqueAsync()
    {
        var promise = new TaskCompletionSource<int>();

        ToOpaque(() =>
        {
            promise.SetResult(0);
        });

        return promise.Task;
    }

    public Task ToTransparentAsync()
    {
        var promise = new TaskCompletionSource<int>();

        ToTransparent(() =>
        {
            promise.SetResult(0);
        });

        return promise.Task;
    }

    private void DoTransition(float startValue01, float endValue01, Action onComplete)
    {
        _tweenSettings.duration = _durationInSeconds;

        var settings = new TweenSettings<float>
        {
            startValue = startValue01,
            endValue = endValue01,
            startFromCurrent = false,
            settings = _tweenSettings,
        };

        Tween.Custom(settings, SetPercentage).OnComplete(onComplete);
    }

    private void OnCompleteToOpaque()
    {
        _onComplete?.Invoke();
    }

    private void OnCompleteToTransparent()
    {
        _quad.gameObject.SetActive(false);
        BlockMouseInput(false);

        _onComplete?.Invoke();
    }

    private void SetupSize()
    {
        _screenSize.x = Screen.width;
        _screenSize.y = Screen.height;
    }

    private void OnResolutionChanged()
    {
        if (_renderTexture != null)
        {
            Destroy(_renderTexture);
        }

        var width = Mathf.RoundToInt(_screenSize.x * _resolutionMultiplier);
        var height = Mathf.RoundToInt(_screenSize.y * _resolutionMultiplier);
        _renderTexture = new RenderTexture(width, height, 0);

        _camera.targetTexture = _renderTexture;

        if (_rawImage != null)
        {
            _rawImage.texture = _renderTexture;
        }

        if (_visualElement != null)
        {
            _visualElement.style.backgroundImage = Background.FromRenderTexture(_renderTexture);
        }

        var aspect = (float)_screenSize.x / _screenSize.y;
        var worldHeight = _camera.orthographicSize * 2;
        var worldWidth = aspect * worldHeight;

        _quad.transform.localScale = new Vector3(worldWidth, worldHeight, 0);
    }

    private void SetPercentage(float value)
    {
        _dynamicMaterial.SetFloat("_Percentage01", value);
    }

    private void BlockMouseInput(bool blocked)
    {
        if (_visualElement != null)
        {
            _visualElement.pickingMode = blocked ? PickingMode.Position : PickingMode.Ignore;
        }
    }

    [ContextMenu(nameof(EditorOnlyToOpaque))]
    private void EditorOnlyToOpaque()
    {
        ToOpaque(null);
    }

    [ContextMenu(nameof(EditorOnlyToTransparent))]
    private void EditorOnlyToTransparent()
    {
        ToTransparent(null);
    }
}
