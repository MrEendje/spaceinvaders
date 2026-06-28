using UnityEngine;

// Beheert de beweging, het schieten en botsingen van de speler
public class PlayerController : MonoBehaviour
{
    // === INSPECTOR INSTELLINGEN ===
    [SerializeField] private float speed = 7f;              // Bewegingssnelheid van de speler
    [SerializeField] private GameObject playerProjectile;   // Het kogel-prefab dat gespawnd wordt

    private Rigidbody2D rb;           // Physics component van de speler
    private GameManager gameManager;  // Referentie naar de GameManager

    // === GRENZEN VAN HET SPEELVELD ===
    private float leftBoundary = -8f;  // Speler kan niet verder naar links
    private float rightBoundary = 8f;  // Speler kan niet verder naar rechts

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gameManager = FindAnyObjectByType<GameManager>();

        // Zwaartekracht uitzetten zodat de speler niet naar beneden valt
        if (rb != null)
            rb.gravityScale = 0;
    }

    private void Update()
    {
        // Geen input verwerken als het spel voorbij is
        if (gameManager != null && gameManager.IsGameOver) return;

        // Speler schiet met de spatiebalk
        if (Input.GetKeyDown(KeyCode.Space))
            Shoot();
    }

    private void FixedUpdate()
    {
        // Geen beweging als het spel voorbij is
        if (gameManager != null && gameManager.IsGameOver) return;

        // Horizontale input uitlezen (-1, 0 of 1)
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, 0);

        // Speler binnen de grenzen houden
        float clampedX = Mathf.Clamp(transform.position.x, leftBoundary, rightBoundary);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

    // Spawnt een kogel boven de speler, maar alleen als er geen kogel in de lucht is
    private void Shoot()
    {
        if (GameObject.FindGameObjectsWithTag("PlayerProjectile").Length == 0)
        {
            Vector3 spawnPos = transform.position + new Vector3(0, 0.6f, 0);
            Instantiate(playerProjectile, spawnPos, Quaternion.identity);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySound(AudioManager.Instance.playerShootSound, 1f);
        }
    }

    // Wordt aangeroepen als de speler iets raakt
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Vijandelijke kogel raakt de speler
        if (other.CompareTag("EnemyProjectile"))
        {
            Destroy(other.gameObject); // Vernietig de kogel
            ScreenShake.ShakeMedium();

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySound(AudioManager.Instance.playerHitSound, 1f);

            if (gameManager != null)
                gameManager.LoseLife(); // Leven aftrekken
        }

        // Vijand botst direct tegen de speler aan
        if (other.CompareTag("Enemy"))
        {
            if (gameManager != null)
                gameManager.AddScore(10);

            Destroy(other.gameObject);
            ScreenShake.ShakeLight();
        }
    }
}