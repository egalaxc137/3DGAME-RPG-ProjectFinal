using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button continueButton;
    [SerializeField] private string gameSceneName = "01_Playground";
    [SerializeField] private string saveFileName = "savegame.json";

    private string FilePath =>
        Path.Combine(Application.persistentDataPath, saveFileName);

    private void Start()
    {
        continueButton.interactable = File.Exists(FilePath);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void NewGame()
    {
        PlayerPrefs.SetInt(SaveManager.LoadOnStartKey, 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene(gameSceneName);
    }

    public void ContinueGame()
    {
        PlayerPrefs.SetInt(SaveManager.LoadOnStartKey, 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
