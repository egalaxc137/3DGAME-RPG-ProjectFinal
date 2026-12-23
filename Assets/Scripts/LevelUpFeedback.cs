using System.Collections;
using UnityEngine;

public class LevelUpFeedback : MonoBehaviour
{
    [Header("Source")]
    [SerializeField] private LevelSystem levelSystem;

    [Header("Feedback")]
    [SerializeField] private ParticleSystem auraEffect;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip levelUpClip;
    [SerializeField] private GameObject levelUpBanner;

    [Header("Tuning")]
    [SerializeField] private float volume = 0.7f;
    [SerializeField] private float bannerDuration = 1.5f;

    private void OnEnable()
    {
        levelSystem.OnLevelUp += HandleLevelUp;
    }

    private void OnDisable()
    {
        levelSystem.OnLevelUp -= HandleLevelUp;
    }

    private void Start()
    {
        if (levelUpBanner != null)
        {
            levelUpBanner.SetActive(false);
        }
    }

    private void HandleLevelUp(int newLevel)
    {
        if (auraEffect != null)
        {
            auraEffect.Play();
        }

        if (audioSource != null && levelUpClip != null)
        {
            audioSource.PlayOneShot(levelUpClip, volume);
        }

        if (levelUpBanner == null)
        {
            return;
        }

        StopAllCoroutines();
        StartCoroutine(ShowBannerRoutine());
    }

    private IEnumerator ShowBannerRoutine()
    {
        levelUpBanner.SetActive(true);
        yield return new WaitForSeconds(bannerDuration);
        levelUpBanner.SetActive(false);
    }
}