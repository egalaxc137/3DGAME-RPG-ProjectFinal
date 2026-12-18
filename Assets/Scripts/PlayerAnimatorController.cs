using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimatorController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerLocomotion locomotion;
    [SerializeField] private FootstepAudio footstepAudio;

    [Header("Tuning")]
    [SerializeField] private float speedDampTime = 0.1f;
    [SerializeField] private float fallThreshold = -2.5f;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int GroundedHash = Animator.StringToHash("Grounded");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int FreeFallHash = Animator.StringToHash("FreeFall");

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        locomotion.OnJumped += HandleJumped;
    }

    private void OnDisable()
    {
        locomotion.OnJumped -= HandleJumped;
    }

    private void Update()
    {
        _animator.SetFloat(
            SpeedHash, locomotion.CurrentSpeed, speedDampTime, Time.deltaTime);
        _animator.SetBool(GroundedHash, locomotion.IsGrounded);

        bool isFalling = !locomotion.IsGrounded
            && locomotion.VerticalVelocity < fallThreshold;
        _animator.SetBool(FreeFallHash, isFalling);
    }

    private void HandleJumped()
    {
        _animator.SetTrigger(JumpHash);
    }

    private void OnFootstep(AnimationEvent animationEvent)
    {
        if (animationEvent.animatorClipInfo.weight <= 0.5f)
        {
            return;
        }
        footstepAudio.PlayRandomFootstep();
    }

    private void OnLand(AnimationEvent animationEvent)
    {
        footstepAudio.PlayLanding();
    }
}