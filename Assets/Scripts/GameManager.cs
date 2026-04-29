using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Transform player1;
    public Transform player2;

    public float loseHeight = -2f;

    public GameObject winTextObject;
    public TextMeshProUGUI winText;

    public TextMeshProUGUI scoreText;

    private int scoreP1;
    private int scoreP2;

    private bool gameEnded = false;

    void Start()
    {
        scoreP1 = PlayerPrefs.GetInt("P1", 0);
        scoreP2 = PlayerPrefs.GetInt("P2", 0);

        UpdateScoreUI();
    }

    void Update()
    {
        if (gameEnded) return;

        if (player1.position.y < loseHeight)
        {
            scoreP2++;
            PlayerPrefs.SetInt("P2", scoreP2);
            EndGame("Player 2 wygra³!");
        }

        if (player2.position.y < loseHeight)
        {
            scoreP1++;
            PlayerPrefs.SetInt("P1", scoreP1);
            EndGame("Player 1 wygra³!");
        }
    }

    void EndGame(string message)
    {
        gameEnded = true;

        winTextObject.SetActive(true);
        winText.text = message;

        UpdateScoreUI();

        Invoke(nameof(Restart), 3f);
    }

    void UpdateScoreUI()
    {
        scoreText.text = "Player 1: " + scoreP1 + "     Player 2: " + scoreP2;
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ResetScores()
    {
        PlayerPrefs.DeleteAll();

        scoreP1 = 0;
        scoreP2 = 0;

        UpdateScoreUI();
    }
}