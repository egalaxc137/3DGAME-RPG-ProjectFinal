using UnityEngine;

[RequireComponent(typeof(Health))]
public class ExpReward : MonoBehaviour
{
    [SerializeField] private int expAmount = 25;
    [SerializeField] private LevelSystem playerLevelSystem;

    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();

        if (playerLevelSystem == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerLevelSystem = player.GetComponent<LevelSystem>();
            }
        }
    }

    private void OnEnable()
    {
        _health.OnDeath += GrantExp;
    }

    private void OnDisable()
    {
        _health.OnDeath -= GrantExp;
    }

    private void GrantExp()
    {
        if (playerLevelSystem != null)
        {
            playerLevelSystem.AddExp(expAmount);
        }
    }
}
