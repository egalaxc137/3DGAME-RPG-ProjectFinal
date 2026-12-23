using UnityEngine;

[RequireComponent(typeof(Health))]
public class StatsHealthLink : MonoBehaviour
{
    [SerializeField] private CharacterStats stats;
    [SerializeField] private LevelSystem levelSystem;

    private Health _health;
    private void Awake()
    {
        _health = GetComponent<Health>();
    }
    private void OnEnable()
    {
        stats.OnStatsChanged += ApplyMaxHealth;
        levelSystem.OnLevelUp += HandleLevelUp;
    }
    private void OnDisable()
    {
        stats.OnStatsChanged -= ApplyMaxHealth;
        levelSystem.OnLevelUp -= HandleLevelUp;
    }
    private void Start()
    {
        ApplyMaxHealth();
    }
    private void ApplyMaxHealth()
    {
        _health.SetMaxHealth(stats.MaxHealth, true);
    }
    private void HandleLevelUp(int newLevel)
    {
        _health.SetMaxHealth(stats.MaxHealth, true);
        _health.Heal(stats.MaxHealth);
    }
}
