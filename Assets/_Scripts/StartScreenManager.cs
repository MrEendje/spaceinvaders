using UnityEngine;
using TMPro;
using UnityEngine.UI;

// Beheert het startscherm dat getoond wordt voordat het spel begint
public class StartScreenManager : MonoBehaviour
{
    // === INSPECTOR REFERENTIES ===
    [Header("UI Referenties")]
    public GameObject startScreenPanel;      // Het panel dat het startscherm bevat
    public TextMeshProUGUI highscoreText;    // Tekst die de highscore toont
    public Button playButton;                // Knop om het spel te starten

    private void Start()
    {
        // Highscore ophalen uit PlayerPrefs (0 als er nog nooit een score is opgeslagen)
        int highscore = PlayerPrefs.GetInt("Highscore", 0);
        highscoreText.text = "Highscore: " + highscore;

        // Startscherm tonen en het spel pauzeren totdat de speler op Play drukt
        startScreenPanel.SetActive(true);
        Time.timeScale = 0f;

        // Play knop koppelen aan de StartGame methode
        playButton.onClick.AddListener(StartGame);
    }

    // Wordt aangeroepen als de speler op de Play knop drukt
    public void StartGame()
    {
        startScreenPanel.SetActive(false); // Startscherm verbergen
        Time.timeScale = 1f;              // Spel hervatten
    }
}