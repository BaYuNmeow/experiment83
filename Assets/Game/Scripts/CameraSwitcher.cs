using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSwitcher : MonoBehaviour
{
    [SerializeField] private CinemachineCamera _freelookCam;
    [SerializeField] private CinemachineCamera _aimCam;
    [SerializeField] private CinemachineInputAxisController _inputAxisController;
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private PlayerController _player;
    [SerializeField] private GameObject _crosshairUI;
    [SerializeField] private PlayerControls _input;
    
    private InputAction _aimAction;
    private bool _isAiming = false;
    private Transform _yawTarget;
    private Transform _pitchTarget;
    
    private AimCameraController _aimCamController;
    
    void Start()
    {
        _aimCamController = _aimCam.GetComponent<AimCameraController>();
        _inputAxisController = _freelookCam.GetComponent<CinemachineInputAxisController>();
        
        _input = new PlayerControls();
        _input.Enable();
        _aimAction = _input.Gameplay.Aim;
    }

    void Update()
    {
        bool aimPressed = _aimAction.IsPressed();
        _player.IsAiming = aimPressed;

        if (aimPressed && !_isAiming)
        {
            EnterAimMode();
        }
        else if (!aimPressed && _isAiming)
        {
            ExitAimMode();
        }
    }

    private void EnterAimMode()
    {
        _isAiming = true;
        SnapAimCameraToPlayerForward();
        
        _aimCam.Priority = 20;
        _freelookCam.Priority = 10;
        
        _inputAxisController.enabled = false;
        _aimCamController.enabled = true;
    }
    
    private void ExitAimMode()
    {
        _isAiming = false;
        SnapFreeLookBehindPlayer();
        
        _aimCam.Priority = 10;
        _freelookCam.Priority = 20;
        
        _inputAxisController.enabled = true;
        _aimCamController.enabled = false;
    }

    private void SnapAimCameraToPlayerForward()
    {
        _aimCamController.SetYawPitchFromCameraForward(_freelookCam.transform);
    }

    private void SnapFreeLookBehindPlayer()
    {
        CinemachineOrbitalFollow orbitalFollow = _freelookCam.GetComponent<CinemachineOrbitalFollow>();
        Vector3 forward = _aimCam.transform.forward;
        float angle = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
        orbitalFollow.HorizontalAxis.Value = angle;
    }
}
