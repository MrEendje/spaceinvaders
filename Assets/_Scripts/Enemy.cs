using UnityEngine;

// Beheert het gedrag van een vijand: schieten en geraakt worden
public class Enemy : MonoBehaviour
{
    [SerializeField] private GameObject enemyProjectile;          // Het projectiel dat de vijand afvuurt
    [SerializeField] private float minShootInterval = 4f;         // Minimale tijd tussen schoten
    [SerializeField] private float maxShootInterval = 7f;         // Maximale tijd tussen schoten

    private float nextShootTime; // Tijdstip waarop de vijand volgende keer mag schieten

    private void Start()
    {
        // Eerste schot na een willekeurige vertraging zodat niet alles tegelijk schiet
        nextShootTime = Time.time + Random.Range(2f, 5f);
    }

    private void Update()
    {
        // Alleen de onderste vijand in een kolom mag schieten
        if (!IsLowestInColumn()) return;

        if (Time.time >= nextShootTime)
        {
            Shoot();
            nextShootTime = Time.time + Random.Range(minShootInterval, maxShootInterval);
        }
    }

    // Controleert of deze vijand de laagste is in zijn kolom
    private bool IsLowestInColumn()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.8f);

        foreach (Collider2D hit in hits)
        {
            if (hit != null && hit.CompareTag("Enemy") && hit.transform != transform)
            {
                // Als er een vijand onder deze vijand zit, is hij niet de laagste
                if (hit.transform.position.y < transform.position.y - 0.1f)
                    return false;
            }
        }

        return true;
    }

    // Spawnt een projectiel onder de vijand
    private void Shoot()
    {
        if (enemyProjectile == null) return;

        Vector3 spawnPos = transform.position + Vector3.down * 0.7f;
        Instantiate(enemyProjectile, spawnPos, Quaternion.identity);

        if (AudioManager.Instance != null && AudioManager.Instance.enemyShootSound != null)
            AudioManager.Instance.PlaySound(AudioManager.Instance.enemyShootSound, 0.8f);
    }

    // Wordt aangeroepen als de vijand geraakt wordt door een speler-kogel
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("PlayerProjectile"))
            return;

        // Score wordt afgehandeld in PlayerProjectile.cs
        // Hier alleen geluid en objecten vernietigen
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound(AudioManager.Instance.enemyHitSound, 1f);

        Destroy(other.gameObject); // Vernietig de kogel
        Destroy(gameObject);       // Vernietig de vijand
    }
}