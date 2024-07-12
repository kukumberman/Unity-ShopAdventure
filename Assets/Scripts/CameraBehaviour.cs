using UnityEngine;
using Kukumberman.Polyoshapes.Enums;
using Cinemachine;

public sealed class CameraBehaviour : MonoBehaviour
{
    [SerializeField]
    private CinemachineVirtualCamera[] _virtualCameras;

    [SerializeField]
    private Transform _mainMenuFollowTarget;

    public void SwitchToPoint(StateType state)
    {
        var stateName = state.ToString();

        for (int i = 0; i < _virtualCameras.Length; i++)
        {
            var vcam = _virtualCameras[i];

            var active = vcam.name.Contains(stateName);

            vcam.gameObject.SetActive(active);
        }
    }

    public void Setup()
    {
        var vcam = GetVirtualCamera(StateType.MainMenu);

        vcam.LookAt = _mainMenuFollowTarget;

        var composer = vcam.GetCinemachineComponent<CinemachineComposer>();

        if (composer == null)
        {
            vcam.AddCinemachineComponent<CinemachineComposer>();
        }
    }

    private CinemachineVirtualCamera GetVirtualCamera(StateType state)
    {
        var stateName = state.ToString();

        for (int i = 0; i < _virtualCameras.Length; i++)
        {
            var vcam = _virtualCameras[i];

            if (vcam.name.Contains(stateName))
            {
                return vcam;
            }
        }

        return null;
    }
}
