using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject menuPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI recordText;
    public GameObject continueButton;

    private bool isPaused = false;

    void Update()
    {
        // Открытие/закрытие меню на Escape (только если игрок еще жив)
        if (Input.GetKeyDown(KeyCode.Escape) && titleText.text != "GAME OVER")
        {
            if (isPaused)
                Resume();
            else
                PauseGame();
        }
    }

    // Логика паузы
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; // Замораживаем физику и время
        menuPanel.SetActive(true);
        titleText.text = "PAUSED";
        continueButton.SetActive(true); // Кнопка продолжить нужна
        ShowRecord();
    }

    // Логика смерти
    public void GameOver()
    {
        Time.timeScale = 0f; // Замораживаем игру
        menuPanel.SetActive(true);
        titleText.text = "GAME OVER";
        continueButton.SetActive(false); // После смерти продолжать нельзя

        // Проверяем и сохраняем новый рекорд, если он побит
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.CheckHighScore();
        }
        ShowRecord();
    }

    // Показ рекорда из PlayerPrefs
    private void ShowRecord()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        recordText.text = "Record: " + highScore;
    }

    // Кнопка "Продолжить"
    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f; // Запускаем время обратно
        menuPanel.SetActive(false);
    }

    // Кнопка "Новая игра"
    public void Restart()
    {
        Time.timeScale = 1f; // Сбрасываем заморозку времени перед рестартом!
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}