using UnityEngine;

// AudioManager beheert alle geluidseffecten in het spel via één centraal punt
public class AudioManager : MonoBehaviour
{
    // Statische instantie zodat elk script AudioManager kan bereiken via AudioManager.Instance
    public static AudioManager Instance;

    [Header("Player Sounds")]
    public AudioClip playerShootSound; // Geluid als de speler schiet
    public AudioClip playerHitSound;   // Geluid als de speler geraakt wordt
    public AudioClip playerDeathSound; // Geluid als de speler doodgaat

    [Header("Enemy Sounds")]
    public AudioClip enemyShootSound; // Geluid als een vijand schiet
    public AudioClip enemyHitSound;   // Geluid als een vijand geraakt wordt

    private AudioSource audioSource; // De AudioSource component die de geluiden afspeelt

    private void Awake()
    {
        // Singleton patroon: zorg dat er maar één AudioManager bestaat in de hele game
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Blijft bestaan als een nieuwe scene geladen wordt
        }
        else
        {
            // Als er al een AudioManager bestaat, vernietig dan deze duplicaat
            Destroy(gameObject);
        }

        // AudioSource ophalen, of aanmaken als die er nog niet op zit
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    // Speelt een geluid af met een opgegeven volume (standaard 1.0 = maximaal)
    // PlayOneShot zorgt dat meerdere geluiden tegelijk kunnen spelen
    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip, volume);
    }
}