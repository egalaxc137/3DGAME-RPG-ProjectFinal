using UnityEngine;

[RequireComponent(typeof(Health))]
public class LootDropper : MonoBehaviour
{
    [SerializeField] private LootTable lootTable;
    [SerializeField] private ItemPickup fallbackPickupPrefab;
    [SerializeField] private float spawnHeight = 0.5f;
    [SerializeField] private float scatterRadius = 0.6f;
    [SerializeField] private CurrencyManager playerCurrency;

    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();

        if (playerCurrency == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerCurrency = player.GetComponent<CurrencyManager>();
            }
        }
    }

    private void OnEnable()
    {
        _health.OnDeath += DropLoot;
    }

    private void OnDisable()
    {
        _health.OnDeath -= DropLoot;
    }

    private void DropLoot()
    {
        if (playerCurrency != null)
        {
            int gold = Random.Range(lootTable.minGold, lootTable.maxGold + 1);
            playerCurrency.Add(gold);
        }

        if (lootTable == null)
        {
            return;
        }

        LootTable.Entry entry = lootTable.Roll();

        if (entry == null || entry.item == null)
        {
            return;
        }

        int amount = Random.Range(entry.minAmount, entry.maxAmount + 1);

        Vector2 offset = Random.insideUnitCircle * scatterRadius;
        Vector3 position = transform.position
            + new Vector3(offset.x, spawnHeight, offset.y);

        ItemPickup prefab = entry.item.worldPrefab != null
            ? entry.item.worldPrefab
            : fallbackPickupPrefab;

        if (prefab == null)
        {
            Debug.LogWarning($"No prefab for {entry.item.displayName}");
            return;
        }

        ItemPickup pickup = Instantiate(prefab, position, Quaternion.identity);
        pickup.Setup(entry.item, amount);
    }
}