using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerCombat : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private DamageDealer weaponDealer;
    [SerializeField] private CharacterStats stats;

    [Header("Combo")]
    [SerializeField] private int maxCombo = 3;
    [SerializeField] private float comboResetTime = 1.5f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] swingClips;

    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int ComboIndexHash = Animator.StringToHash("ComboIndex");

    private Animator _animator;
    private int _comboIndex;
    private float _lastAttackTime;
    private bool _isAttacking;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Time.time - _lastAttackTime > comboResetTime)
        {
            _comboIndex = 0;
        }

        if (input.AttackPressed && !_isAttacking)
        {
            PerformAttack();
        }
    }

    private void PerformAttack()
    {
        _comboIndex = _comboIndex % maxCombo + 1;
        _animator.SetInteger(ComboIndexHash, _comboIndex);
        _animator.SetTrigger(AttackHash);
        _lastAttackTime = Time.time;
        _isAttacking = true;

        PlayRandomClip(swingClips);
    }

    private void PlayRandomClip(AudioClip[] clips)
    {
        if (audioSource == null || clips == null || clips.Length == 0)
        {
            return;
        }

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private void OnAttackWindowOpen()
    {
        weaponDealer.BeginSwing(stats.TotalAttack);
    }

    private void OnAttackWindowClose()
    {
        weaponDealer.EndSwing();
    }

    private void OnAttackFinished()
    {
        _isAttacking = false;
    }
}