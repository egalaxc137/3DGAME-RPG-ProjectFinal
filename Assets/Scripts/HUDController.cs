using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("Sources")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private LevelSystem levelSystem;

    [Header("Health")]
    [SerializeField] private Image healthFill;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private float barSmoothing = 6f;

    [Header("Experience")]
    [SerializeField] private Image expFill;
    [SerializeField] private TextMeshProUGUI levelText;

    private float _targetHealthFill = 1f;

    private void OnEnable()
    {
        playerHealth.OnHealthChanged += HandleHealthChanged;
        levelSystem.OnExpChanged += HandleExpChanged;
        levelSystem.OnLevelUp += HandleLevelUp;
    }

    private void OnDisable()
    {
        playerHealth.OnHealthChanged -= HandleHealthChanged;
        levelSystem.OnExpChanged -= HandleExpChanged;
        levelSystem.OnLevelUp -= HandleLevelUp;
    }

    private void Start()
    {
        HandleHealthChanged(playerHealth.CurrentHealth,
            playerHealth.MaxHealth);
        HandleExpChanged(levelSystem.CurrentExp,
            levelSystem.ExpToNextLevel);
        HandleLevelUp(levelSystem.Level);
    }

    private void Update()
    {
        healthFill.fillAmount = Mathf.Lerp(healthFill.fillAmount,
            _targetHealthFill, Time.deltaTime * barSmoothing);
    }

    private void HandleHealthChanged(int current, int max)
    {
        _targetHealthFill = max <= 0 ? 0f : (float)current / max;
        healthText.text = $"{current} / {max}";
    }

    private void HandleExpChanged(int current, int required)
    {
        expFill.fillAmount = required <= 0 ? 1f : (float)current / required;
    }

    private void HandleLevelUp(int newLevel)
    {
        levelText.text = $"Lv. {newLevel}";
    }
}
