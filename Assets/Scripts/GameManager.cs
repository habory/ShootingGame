using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("플레이어")]
    public PlayerHealth player1Health;
    public PlayerHealth player2Health;

    [Header("GameOverUI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI winnerText;

    private bool isGameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (gameOverPanel != null) {
            gameOverPanel.SetActive(false);
        }
    }

    public void OnPlayerDied(PlayerHealth deadPlayer) {
        if (isGameOver) return;
        isGameOver = true;

        if (winnerText != null) {
            string winner = (deadPlayer == player1Health) ? "P2" : "P1";
            winnerText.text = $"{winner} Win!";
        }

        if (gameOverPanel != null) {
            gameOverPanel.SetActive(true);
        }

        PlayerController p1 = player1Health.GetComponent<PlayerController>();
        PlayerController p2 = player2Health.GetComponent<PlayerController>();
        if (p1 != null) p1.enabled = false;
        if (p2 != null) p2.enabled = false;
    }

    public void Restart() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}