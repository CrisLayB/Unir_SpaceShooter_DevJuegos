using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneGameManager : MonoBehaviour
{
    public static SceneGameManager Instance { get; private set; }

    public static void RegisterSceneGameManager(SceneGameManager manager)
    {
        if (Instance == null)
        {
            Instance = manager;
        }
        else
        {
            Debug.LogWarning("SceneGameManager already registered. Ignoring new registration.");
        }
    }

    public void MainMenu()
    {
        Time.timeScale = 1f; // Ensure time scale is reset
        SceneManager.LoadScene("MainMenu");
    }

    public void StartGame()
    {
        Time.timeScale = 1f; // Ensure time scale is reset
        SceneManager.LoadScene("Level1");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f; // Ensure time scale is reset
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void FreezeGame()
    {
        Time.timeScale = 0f;
    }

    public void UnfreezeGame()
    {
        Time.timeScale = 1f; // Ensure time scale is reset
    }

    public void QuitGame()
    {
        Time.timeScale = 1f; // Ensure time scale is reset
        // Quit in Unity Editor
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        // Quit in Ejecutable Game
        #else
            Application.Quit();
        #endif
    }
}
