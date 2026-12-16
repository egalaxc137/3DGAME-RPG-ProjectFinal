using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerLocomotion : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2.5f;
    [SerializeField] private float sprintSpeed = 6f;
    [SerializeField] private float speedChangeRate = 10f;

    [Header("Rotation")]
    [SerializeField] private float rotationSmoothTime = 0.12f;

    [Header("Gravity and Jump")]
    [SerializeField] private float gravity = -15f;
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float groundedStickForce = -2f;

    private CharacterController _controller;
    private PlayerInputReader _input;
    private Transform _cameraTransform;

    private float _currentSpeed;
    private float _verticalVelocity;
    private float _rotationVelocity;

    public float CurrentSpeed => _currentSpeed;
    public bool IsGrounded => _controller.isGrounded;
    public float VerticalVelocity => _verticalVelocity;

    public event Action OnJumped;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _input = GetComponent<PlayerInputReader>();
        _cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        ApplyGravity();
        HandleJump();
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector2 input = _input.MoveInput;
        float targetSpeed = _input.SprintHeld ? sprintSpeed : walkSpeed;

        if (input == Vector2.zero)
        {
            targetSpeed = 0f;
        }

        _currentSpeed = Mathf.Lerp(
            _currentSpeed, targetSpeed, Time.deltaTime * speedChangeRate);

        Vector3 moveDirection = Vector3.zero;

        if (input != Vector2.zero)
        {
            float targetAngle = Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg
                + _cameraTransform.eulerAngles.y;

            float smoothedAngle = Mathf.SmoothDampAngle(
                transform.eulerAngles.y, targetAngle,
                ref _rotationVelocity, rotationSmoothTime);

            transform.rotation = Quaternion.Euler(0f, smoothedAngle, 0f);

            moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
        }

        Vector3 velocity =
            moveDirection * _currentSpeed + Vector3.up * _verticalVelocity;

        _controller.Move(velocity * Time.deltaTime);
    }

    private void ApplyGravity()
    {
        if (_controller.isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = groundedStickForce;
        }
        else
        {
            _verticalVelocity += gravity * Time.deltaTime;
        }
    }

    private void HandleJump()
    {
        if (_controller.isGrounded && _input.JumpPressed)
        {
            _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            OnJumped?.Invoke();
        }
    }
}