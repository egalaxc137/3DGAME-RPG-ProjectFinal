using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;

    public bool IsPaused { get; private set; }

    private void Start()
    {
        panelRoot.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Toggle();
        }
    }

    public void Toggle()
    {
        IsPaused = !IsPaused;
        panelRoot.SetActive(IsPaused);
        Time.timeScale = IsPaused ? 0f : 1f;
        Cursor.lockState = IsPaused
            ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = IsPaused;
    }

    public void Resume()
    {
        if (IsPaused)
        {
            Toggle();
        }
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("00_MainMenu");
    }
}
