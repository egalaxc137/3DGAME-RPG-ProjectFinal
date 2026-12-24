using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Health))]
public class BossController : MonoBehaviour
{
    [Header("Fight Start")]
    [SerializeField] private float activationRange = 20f;

    [Header("Enraged Phase")]
    [SerializeField] private float phaseThreshold = 0.5f;
    [SerializeField] private float enragedSpeedMultiplier = 1.4f;
    [SerializeField] private ParticleSystem enrageEffect;

    [Header("UI")]
    [SerializeField] private BossHealthBarUI healthBar;

    private static readonly int EnragedHash = Animator.StringToHash("Enraged");

    private Health _health;
    private NavMeshAgent _agent;
    private Animator _animator;
    private Transform _player;
    private bool _isFightActive;
    private bool _hasEnraged;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponentInChildren<Animator>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            _player = player.transform;
        }
    }

    private void OnEnable()
    {
        _health.OnHealthChanged += HandleHealthChanged;
        _health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        _health.OnHealthChanged -= HandleHealthChanged;
        _health.OnDeath -= HandleDeath;
    }

    private void Update()
    {
        if (_isFightActive || _player == null || _health.IsDead)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, _player.position);
        if (distance <= activationRange)
        {
            _isFightActive = true;
            healthBar.Show(_health.MaxHealth);
        }
    }

    private void HandleHealthChanged(int current, int max)
    {
        if (!_isFightActive)
        {
            return;
        }

        healthBar.SetValue(current, max);

        if (_hasEnraged)
        {
            return;
        }

        float ratio = max <= 0 ? 0f : (float)current / max;
        if (ratio <= phaseThreshold)
        {
            EnterEnragedPhase();
        }
    }

    private void EnterEnragedPhase()
    {
        _hasEnraged = true;
        _agent.speed *= enragedSpeedMultiplier;
        _animator.SetBool(EnragedHash, true);

        if (enrageEffect != null)
        {
            enrageEffect.Play();
        }
    }

    private void HandleDeath()
    {
        healthBar.Hide();
        GameManager.Instance.TriggerVictory();
    }
}