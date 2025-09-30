using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class AimCameraController : MonoBehaviour
{
    [SerializeField] private Transform _yawTarget;
    [SerializeField] private Transform _pitchTarget;
    [SerializeField] private InputActionReference _lookInput;
    [SerializeField] private InputActionReference _switchShouldInput;
    [SerializeField] private float _mouseSensitivity = 0.05f;
    [SerializeField] private float _pitchMin = -40f;
    [SerializeField] private float _pitchMax = 80f;
    [SerializeField] private CinemachineThirdPersonFollow _aimCam;
    [SerializeField] private float _shoulderSwitchSpeed = 5f;
    
    private float _yaw;
    private float _pitch;
    private float _targetCameraSide;

    private void Awake()
    {
        _aimCam = GetComponent<CinemachineThirdPersonFollow>();
        _targetCameraSide = _aimCam.CameraSide;
    }

    private void Start()
    {
        Vector3 angles = _yawTarget.rotation.eulerAngles;
        _yaw = angles.y;
        _pitch = angles.x;
        _lookInput.asset.Enable();
    }

    private void OnEnable()
    {
        _switchShouldInput.action.Enable();
        _switchShouldInput.action.performed += OnSwitchShoulder;
    }

    private void OnDisable()
    {
        _switchShouldInput.action.Disable();
        _switchShouldInput.action.performed -= OnSwitchShoulder;
    }

    private void Update()
    {
        Vector2 look = _lookInput.action.ReadValue<Vector2>();

        _yaw += look.x * _mouseSensitivity;
        _pitch -= look.y * _mouseSensitivity;
        _pitch = Mathf.Clamp(_pitch, _pitchMin, _pitchMax);
    
        _yawTarget.rotation = Quaternion.Euler(0f, _yaw, 0f);
        _pitchTarget.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    
        _aimCam.CameraSide = Mathf.Lerp(_aimCam.CameraSide, _targetCameraSide, Time.deltaTime * _shoulderSwitchSpeed);
    }

    private void OnSwitchShoulder(InputAction.CallbackContext context)
    {
        _targetCameraSide = _aimCam.CameraSide < 0.5f ? 1f : 0f;
    }

    public void SetYawPitchFromCameraForward(Transform cameraTransform)
    {
        Vector3 flatForward = cameraTransform.forward;
        flatForward.y = 0f;

        if (flatForward.magnitude < 0.01f) return;
    
        _yaw = Quaternion.LookRotation(flatForward).eulerAngles.y;
        _yawTarget.rotation = Quaternion.Euler(0f, _yaw, 0f);
        _pitchTarget.localRotation = Quaternion.Euler(0f, 0f, 0f);
    }
}