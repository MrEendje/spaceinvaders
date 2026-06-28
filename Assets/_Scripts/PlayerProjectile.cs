using UnityEngine;

// Beheert het gedrag van de kogel die de speler afvuurt
public class PlayerProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 6f;    // Snelheid van de kogel omhoog
    [SerializeField] private float lifetime = 3f; // Seconden voordat de kogel zichzelf vernietigt

    private GameManager gameManager;

    private void Start()
    {
        // GameManager ophalen zodat we score en kills kunnen doorgeven
        gameManager = FindAnyObjectByType<GameManager>();
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // Beweeg de kogel elke frame omhoog
        transform.Translate(Vector2.up * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHit(collision.gameObject);
    }

    // Verwerkt wat er gebeurt als de kogel iets raakt
    private void HandleHit(GameObject target)
    {
        if (target.CompareTag("Enemy"))
        {
            // Score en kill-telling hier afhandelen want Destroy(target)
            // gebeurt voordat Enemy.OnTriggerEnter2D kan afgaan
            if (gameManager != null)
                gameManager.AddScore(10);

            if (AudioManager.Instance != null && AudioManager.Instance.enemyHitSound != null)
                AudioManager.Instance.PlaySound(AudioManager.Instance.enemyHitSound, 1f);

            ScreenShake.ShakeLight();

            Destroy(target);      // Vernietig de vijand
            Destroy(gameObject);  // Vernietig de kogel zelf
            return;
        }

        if (target.CompareTag("Wall"))
        {
            // Kogel verdwijnt als hij een muur raakt
            Destroy(gameObject);
        }
    }
}