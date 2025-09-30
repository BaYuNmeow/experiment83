using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _sprintSpeed = 2f;
    [SerializeField] private float _jumpHeight = 2f;
    [SerializeField] private float _gravity = -9.8f;
    [SerializeField] private Transform _yawTarget;
    
    public bool IsAiming;
    
    private CharacterController _controller;
    private PlayerControls _controls;
    private Vector2 _moveInput;
    private Vector3 _velocity;

    private void Start()
    {
        _controller = GetComponent<CharacterController>();
        InitializeInputSystem();
    }

    private void OnDestroy()
    {
        CleanupInputSystem();
    }

    private void Update()
    {
        HandleMovement();
        HandleGravity();
    }

    private void InitializeInputSystem()
    {
        _controls = new PlayerControls();
        
        _controls.Gameplay.Move.performed += OnMove;
        _controls.Gameplay.Move.canceled += OnMoveCanceled;
        _controls.Gameplay.Jump.performed += OnJump;
        _controls.Gameplay.Sprint.performed += OnSprint;
        _controls.Gameplay.Sprint.canceled += OnSprint;
        
        _controls.Gameplay.Enable();
    }

    private void CleanupInputSystem()
    {
        _controls.Gameplay.Move.performed -= OnMove;
        _controls.Gameplay.Move.canceled -= OnMoveCanceled;
        _controls.Gameplay.Jump.performed -= OnJump;
        _controls.Gameplay.Sprint.performed -= OnSprint;
        _controls.Gameplay.Sprint.canceled -= OnSprint;
        
        _controls?.Dispose();
    }

    private void HandleMovement()
    {
        Vector3 moveDirection = CalculateMoveDirection();
        _controller.Move(moveDirection * _speed * Time.deltaTime);
        HandleCharacterRotation(moveDirection);
    }

    private Vector3 CalculateMoveDirection()
    {
        Vector3 forward;
        Vector3 right;

        if (IsAiming)
        {
            forward = _yawTarget.forward;
            right = _yawTarget.right;
        }
        else
        {
            forward = _cameraTransform.forward;
            right = _cameraTransform.right;
        }

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        return forward * _moveInput.y + right * _moveInput.x;
    }

    private void HandleCharacterRotation(Vector3 moveDirection)
    {
        if (IsAiming)
        {
            RotateTowardsAimDirection();
        }
        else if (moveDirection.magnitude > 0.1f)
        {
            RotateTowardsMoveDirection(moveDirection);
        }
    }

    private void RotateTowardsAimDirection()
    {
        Vector3 lookDirection = _yawTarget.forward;
        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = targetRotation;
        }
    }

    private void RotateTowardsMoveDirection(Vector3 moveDirection)
    {
        Quaternion toRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, toRotation, 10f * Time.deltaTime);
    }

    private void HandleGravity()
    {
        if (_controller.isGrounded && _velocity.y < 0f)
        {
            _velocity.y = -2f;
        }
        
        _velocity.y += _gravity * Time.deltaTime;
        _controller.Move(_velocity * Time.deltaTime);
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        _moveInput = Vector2.zero;
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && _controller.isGrounded)
        {
            _velocity.y = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
        }
    }

    private void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            _speed *= _sprintSpeed;
        }
        else if (context.canceled)
        {
            _speed /= _sprintSpeed;
        }
    }
}