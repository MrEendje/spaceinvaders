using UnityEngine;
using TMPro;
using UnityEngine.UI;

// GameManager beheert de spellogica: score, levens, vijanden, game over en win
public class GameManager : MonoBehaviour
{
    // === INSPECTOR REFERENTIES ===
    [SerializeField] private GameObject enemyPrefab;        // Het vijand-prefab dat gespawnd wordt
    [SerializeField] private TextMeshProUGUI scoreText;     // UI tekst voor de score
    [SerializeField] private TextMeshProUGUI livesText;     // UI tekst voor de levens

    [Header("End Screen")]
    [SerializeField] private GameObject endScreenPanel;     // Het Game Over / Win panel
    [SerializeField] private TextMeshProUGUI endTitleText;  // "GAME OVER" of "YOU WIN"
    [SerializeField] private TextMeshProUGUI endScoreText;  // Toont de eindscore
    [SerializeField] private Button restartButton;          // Knop om te herstarten

    // === SPELSTATUS ===
    private int score = 0;           // Huidige score van de speler
    private int lives = 3;           // Aantal levens (begint op 3)
    private int totalEnemies = 50;   // Totaal aantal vijanden (5 rijen x 10 kolommen)
    private int enemiesKilled = 0;   // Bijhouden hoeveel vijanden gedood zijn
    private bool canLoseLife = true; // Voorkomt dat je meerdere levens tegelijk verliest
    private bool gameOver = false;   // Wordt true zodra het spel voorbij is

    // === VIJAND BEWEGING ===
    private float horizontalSpeed = 1.4f;  // Horizontale snelheid van vijanden
    private float dropAmount = 0.35f;      // Hoe ver vijanden zakken bij richting omdraaien
    private float moveInterval = 0.55f;    // Hoe vaak vijanden bewegen (in seconden)

    // === GRENZEN VAN HET SPEELVELD ===
    private float leftBoundary = -8f;   // Linkergrens
    private float rightBoundary = 8f;   // Rechtergrens
    private float bottomBoundary = -4f; // Ondergrens (vijand bereikt speler)

    // Publieke getter zodat andere scripts kunnen controleren of het spel voorbij is
    public bool IsGameOver => gameOver;

    // Start wordt aangeroepen bij het begin van de scene
    void Start()
    {
        UpdateLivesUI();
        SpawnEnemies();
        InvokeRepeating("MoveEnemies", 1f, moveInterval);

        // Restart knop koppelen aan de RestartGame methode
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        // Zorg dat het endscreen uit staat bij de start
        if (endScreenPanel != null)
            endScreenPanel.SetActive(false);
    }

    // Wordt herhaaldelijk aangeroepen via InvokeRepeating
    private void MoveEnemies()
    {
        if (gameOver) return;

        bool shouldReverse = false;

        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (e == null) continue;

            // Geef de vijand een horizontale snelheid
            Rigidbody2D rb = e.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.linearVelocity = new Vector2(horizontalSpeed, 0);

            // Check of een vijand de linker- of rechtergrens raakt
            if (horizontalSpeed > 0 && e.transform.position.x > rightBoundary)
                shouldReverse = true;
            else if (horizontalSpeed < 0 && e.transform.position.x < leftBoundary)
                shouldReverse = true;

            // Als een vijand de onderkant bereikt, verlies je een leven
            if (e.transform.position.y < bottomBoundary)
            {
                LoseLife();
                Destroy(e);
            }
        }

        if (shouldReverse)
            ReverseDirection();
    }

    // Draait de bewegingsrichting om en laat vijanden zakken
    public void ReverseDirection()
    {
        horizontalSpeed = -horizontalSpeed;

        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (e == null) continue;

            Rigidbody2D rb = e.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.linearVelocity = new Vector2(horizontalSpeed, 0);

            e.transform.Translate(0, -dropAmount, 0);
        }
    }

    // Spawnt een 5x10 grid van vijanden
    private void SpawnEnemies()
    {
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 10; j++)
                Instantiate(enemyPrefab, new Vector3(-7f + (j * 1.4f), 3.5f - (i * 1.1f), 0), Quaternion.identity);
    }

    // Wordt aangeroepen als een vijand geraakt wordt (vanuit Enemy script)
    public void AddScore(int amount)
    {
        score += amount;
        if (scoreText != null) scoreText.text = "Score: " + score;

        // Tel de kill mee en check of alle vijanden dood zijn
        enemiesKilled++;
        if (enemiesKilled >= totalEnemies)
            WinGame();
    }

    // Trekt een leven af van de speler
    public void LoseLife()
    {
        if (!canLoseLife || gameOver) return;

        lives--;
        UpdateLivesUI();

        if (lives <= 0)
            GameOver();
        else
        {
            canLoseLife = false;
            Invoke("ResetCanLoseLife", 1.5f);
        }
    }

    // Zet de cooldown weer aan na 1.5 seconden
    private void ResetCanLoseLife() => canLoseLife = true;

    // Toont het eindscherm met een titel en de score
    private void ShowEndScreen(string titel)
    {
        // Highscore opslaan als de huidige score hoger is
        int oudeHighscore = PlayerPrefs.GetInt("Highscore", 0);
        if (score > oudeHighscore)
        {
            PlayerPrefs.SetInt("Highscore", score);
            PlayerPrefs.Save();
        }

        // Eindscherm invullen en tonen
        if (endTitleText != null) endTitleText.text = titel;
        if (endScoreText != null) endScoreText.text = "Score: " + score;
        if (endScreenPanel != null) endScreenPanel.SetActive(true);

        Time.timeScale = 0f; // Pauzeer het spel
    }

    // Wordt aangeroepen als alle levens op zijn
    private void GameOver()
    {
        gameOver = true;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound(AudioManager.Instance.playerDeathSound, 1f);

        ScreenShake.ShakeHeavy();
        ShowEndScreen("GAME OVER");
    }

    // Wordt aangeroepen als alle vijanden gedood zijn
    private void WinGame()
    {
        gameOver = true;
        ShowEndScreen("YOU WIN!");
    }

    // Werkt de levens-UI bij
    private void UpdateLivesUI()
    {
        if (livesText != null)
            livesText.text = "Lives: " + lives;
    }

    // Herlaadt de huidige scene (gekoppeld aan de Restart knop)
    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}