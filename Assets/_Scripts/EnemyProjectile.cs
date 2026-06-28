using UnityEngine;

// Beheert het gedrag van de kogel die een vijand afvuurt
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 2f; // Snelheid van de kogel naar beneden

    private void Update()
    {
        // Beweeg de kogel elke frame naar beneden richting de speler
        transform.Translate(Vector2.down * speed * Time.deltaTime);
    }
}