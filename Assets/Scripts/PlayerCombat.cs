using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerCombat : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private DamageDealer weaponDealer;

    [Header("Combo")]
    [SerializeField] private int maxCombo = 3;
    [SerializeField] private float comboResetTime = 1.5f;

    [Header("Damage")]
    [SerializeField] private int baseDamage = 10;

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
    }

    private void OnAttackWindowOpen()
    {
        weaponDealer.BeginSwing(baseDamage);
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