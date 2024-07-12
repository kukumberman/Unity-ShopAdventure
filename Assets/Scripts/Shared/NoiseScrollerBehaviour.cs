using System;
using UnityEngine;

public sealed class NoiseScrollerBehaviour : MonoBehaviour
{
    [Serializable]
    private class NoiseParams
    {
        public bool Enabled;
        public float Frequency;
        public Vector3 Amplitude;
    }

    [SerializeField]
    private NoiseParams _noiseParamsPosition;

    [SerializeField]
    private NoiseParams _noiseParamsRotation;

    [SerializeField]
    private Transform _target;

    private Vector3 _noisePosition;
    private Vector3 _noiseRotation;

    private void Update()
    {
        var time = Time.time;

        if (_noiseParamsPosition.Enabled)
        {
            _noisePosition = CalculateNoise(
                time * _noiseParamsPosition.Frequency,
                _noiseParamsPosition.Amplitude
            );
        }

        _target.localPosition = _noiseParamsPosition.Enabled ? _noisePosition : Vector3.zero;

        if (_noiseParamsRotation.Enabled)
        {
            _noiseRotation = CalculateNoise(
                time * _noiseParamsRotation.Frequency,
                _noiseParamsRotation.Amplitude
            );
        }

        _target.localRotation = _noiseParamsRotation.Enabled
            ? Quaternion.Euler(_noiseRotation)
            : Quaternion.identity;
    }

    private Vector3 CalculateNoise(float time, Vector3 amplitude)
    {
        var noise = Vector3.zero;

        noise.x = Mathf.PerlinNoise(123, time);
        noise.y = Mathf.PerlinNoise(456, time);
        noise.z = Mathf.PerlinNoise(789, time);

        noise.x = noise.x * 2 - 1;
        noise.y = noise.y * 2 - 1;
        noise.z = noise.z * 2 - 1;

        noise.x *= amplitude.x;
        noise.y *= amplitude.y;
        noise.z *= amplitude.z;

        return noise;
    }
}
