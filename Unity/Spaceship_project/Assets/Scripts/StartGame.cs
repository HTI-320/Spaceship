using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class StartGame : MonoBehaviour
{
    static int startFrame = -1;

    public static bool ShouldSuppressPlayerFire =>
        IsStartMenuActive || Time.frameCount == startFrame;

    static bool IsStartMenuActive { get; set; }

    public GameObject startMenuUI;
    public GameObject gameOverUI;
    public TMP_Text startPrompt;
    public TMP_Text gameOverPrompt;

    void Start()
    {
        Time.timeScale = 0f;

        if (startMenuUI != null)
        {
            startMenuUI.SetActive(true);
        }

        IsStartMenuActive = startMenuUI != null && startMenuUI.activeInHierarchy;
    }

    void Update()
    {
        float blinkAlpha = 0.25f + (Mathf.Sin(Time.unscaledTime * 4f) + 1f) * 0.375f;
        UpdatePrompt(startPrompt, startMenuUI != null && startMenuUI.activeInHierarchy, blinkAlpha);
        UpdatePrompt(gameOverPrompt, gameOverUI != null && gameOverUI.activeInHierarchy, blinkAlpha);

        bool rightStickClicked = ArduinoInput.Instance != null && ArduinoInput.Instance.Fire2Down;
        if (!rightStickClicked)
        {
            foreach (Gamepad gamepad in Gamepad.all)
            {
                if (gamepad.rightStickButton.wasPressedThisFrame)
                {
                    rightStickClicked = true;
                    break;
                }
            }
        }

        if (!rightStickClicked)
        {
            return;
        }

        if (startMenuUI != null && startMenuUI.activeInHierarchy)
        {
            PlayGame();
        }
        else if (gameOverUI != null && gameOverUI.activeInHierarchy)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void UpdatePrompt(TMP_Text prompt, bool isVisible, float blinkAlpha)
    {
        if (prompt == null)
        {
            return;
        }

        Color color = prompt.color;
        color.a = isVisible ? blinkAlpha : 1f;
        prompt.color = color;
    }

    public void PlayGame()
    {
        if (startMenuUI != null)
        {
            startMenuUI.SetActive(false);
        }

        IsStartMenuActive = false;
        startFrame = Time.frameCount;
        Time.timeScale = 1f;
    }
}