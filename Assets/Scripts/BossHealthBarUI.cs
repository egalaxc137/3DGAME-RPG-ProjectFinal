using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthBarUI : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private Image fillImage;
    [SerializeField] private TextMeshProUGUI bossNameText;
    [SerializeField] private string bossName = "Warlord";
    [SerializeField] private float smoothing = 4f;

    private float _targetFill = 1f;

    private void Start()
    {
        Hide();
    }

    public void Show(int maxHealth)
    {
        root.SetActive(true);
        bossNameText.text = bossName;
        _targetFill = 1f;
        fillImage.fillAmount = 1f;
    }

    public void SetValue(int current, int max)
    {
        _targetFill = max <= 0 ? 0f : (float)current / max;
    }

    public void Hide()
    {
        root.SetActive(false);
    }

    private void Update()
    {
        if (!root.activeSelf)
        {
            return;
        }

        fillImage.fillAmount = Mathf.Lerp(
            fillImage.fillAmount, _targetFill, Time.deltaTime * smoothing);
    }
}
