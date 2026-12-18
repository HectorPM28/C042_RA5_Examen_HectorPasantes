using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;  
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private float speedSmoothTime = 0.1f;
    //Puedes probar las animaciones en el personaje idle sin scripts.
    private void OnEnable()
    {
        // TODO
        movement.JumpStarted += OnJumpStarted;
    }

    private void OnDisable()
    {
        // TODO
        movement.JumpStarted -= OnJumpStarted;
    }

    private void Update()
    {
        // TODO
        animator.SetFloat("Speed", movement.CurrentSpeed, speedSmoothTime, Time.deltaTime);
        animator.SetFloat("VerticalVelocity", movement.VerticalVelocity);
        animator.SetBool("IsGrounded", movement.IsGrounded);
        animator.SetBool("IsCrouching", movement.IsCrouching);
    }

    private void OnJumpStarted()
    {
        // TODO
        animator.SetTrigger("Jump");
    }
}
