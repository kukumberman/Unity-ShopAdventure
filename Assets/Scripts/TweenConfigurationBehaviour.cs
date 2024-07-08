using UnityEngine;
using PrimeTween;

public sealed class TweenConfigurationBehaviour : MonoBehaviour
{
    public static TweenConfigurationBehaviour Singleton;

    public TweenSettings TweenPositionSnap;
    public TweenSettings TweenRotationAngle;

    private void Awake()
    {
        Singleton = this;
    }
}
