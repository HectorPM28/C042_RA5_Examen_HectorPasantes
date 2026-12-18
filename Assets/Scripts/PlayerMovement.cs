using System;
using Unity.Mathematics;
using Unity.Mathematics.Geometry;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;
using UnityEngine.Splines;
using UnityEngine.Splines.Interpolators;
using UnityEngineInternal;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float crouchSpeed = 1.2f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Jump and gravity")]
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpDelay = 0.2f; 

    [Header("Crouch")]
    [SerializeField] private float crouchHeight = 1.2f;

    [Header("References")]
    [SerializeField] private PlayerInputHandler input;
    [SerializeField] private Transform cameraTransform; 

    private CharacterController controller;
    private float verticalVelocity;
    private float standingHeight;
    private float jumpTimer = -1f;

    public float CurrentSpeed { get; private set; }
    public bool IsCrouching { get; private set; }
    public bool IsGrounded => controller.isGrounded;
    public float VerticalVelocity => verticalVelocity;

    public event Action JumpStarted;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        standingHeight = controller.height;
    }

    private void OnEnable()
    {
        input.JumpPressed += OnJumpPressed;
        input.CrouchPressed += OnCrouchPressed;
    }

    private void OnDisable()
    {
        input.JumpPressed -= OnJumpPressed;
        input.CrouchPressed -= OnCrouchPressed;
    }

    private void Update()
    {
        Vector3 moveDirection = GetMoveDirection();
        float targetSpeed = GetTargetSpeed();

        // TODO
        CurrentSpeed = targetSpeed * moveDirection.magnitude;

        RotateTowards(moveDirection);
        UpdateJumpPreparation();
        ApplyGravity();

        // TODO
        Vector3 velocity = moveDirection * targetSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    private Vector3 GetMoveDirection()
    {
        // TODO
        Vector2 moveDirection = input.MoveInput;

        Vector3 direction = new Vector3(moveDirection.x, 0, moveDirection.y);

        return direction;
    }

    private float GetTargetSpeed()
    {
        // TODO
        if (IsCrouching)
        {
            return crouchSpeed;
        }
        if (input.SprintHeld)
        {
            return runSpeed;
        }
        return walkSpeed;
    }

    private void RotateTowards(Vector3 direction)
    {
        // TODO
        if(direction == Vector3.zero)
        {
            return;
        }

        Quaternion rotation = Quaternion.LookRotation(direction);
        transform.rotation = math.slerp(transform.rotation, rotation, rotationSpeed * Time.deltaTime);
    }

    private void OnJumpPressed()
    {
        // TODO
        if (!IsGrounded || jumpTimer < 0 || IsCrouching) return;
        
    }

    private void UpdateJumpPreparation()
    {
        // TODO
        if (!IsGrounded) return;

        jumpTimer += Time.deltaTime;
    }

    private void ApplyGravity()
    {
        // TODO
        if(controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;
    }

    private void OnCrouchPressed()
    {
        // TODO
        if (!controller.isGrounded)
        {
            return;
        }

        IsCrouching = !IsCrouching;

        float newHeight = IsCrouching ? crouchHeight : standingHeight;
        controller.height = newHeight;
        controller.center = new Vector3(0, newHeight / 2, 0);
    }
}
