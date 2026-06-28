using UnityEngine;

// Beheert het schudden van de camera bij explosies en treffers
public class ScreenShake : MonoBehaviour
{
    // Statische instantie zodat elk script ScreenShake kan aanroepen via ScreenShake.Shake()
    private static ScreenShake instance;

    // === INSPECTOR INSTELLINGEN ===
    [SerializeField] private float shakeDuration  = 0.2f;  // Hoe lang de camera schudt (seconden)
    [SerializeField] private float shakeMagnitude = 0.15f; // Hoe hard de camera schudt
    [SerializeField] private float dampingSpeed   = 1.0f;  // Hoe snel het schudden afneemt

    private Vector3 initialPosition;       // Beginpositie van de camera
    private float currentShakeDuration;    // Resterende schudtijd
    private float currentShakeMagnitude;   // Huidige schudsterkte

    private void Awake()
    {
        // Singleton: zorg dat er maar één ScreenShake bestaat
        if (instance == null)
            instance = this;
    }

    private void OnEnable()
    {
        // Sla de startpositie op zodat de camera altijd terugkeert naar de juiste plek
        initialPosition = transform.localPosition;
    }

    private void Update()
    {
        if (currentShakeDuration > 0)
        {
            // Verplaats de camera willekeurig binnen een bol voor het schudeffect
            transform.localPosition = initialPosition + Random.insideUnitSphere * currentShakeMagnitude;

            // Verminder de resterende schudtijd
            currentShakeDuration -= Time.deltaTime * dampingSpeed;
        }
        else
        {
            // Schudden klaar: zet camera terug op beginpositie
            transform.localPosition = initialPosition;
        }
    }

    // Hoofdmethode om het schudden te starten met opgegeven duur en sterkte
    public static void Shake(float duration = 0.2f, float magnitude = 0.15f)
    {
        if (instance != null)
        {
            instance.currentShakeDuration  = duration;
            instance.currentShakeMagnitude = magnitude;
        }
    }

    // Vooringestelde varianten voor gemakkelijk gebruik vanuit andere scripts
    public static void ShakeLight()  => Shake(0.15f, 0.08f); // Licht: vijand geraakt
    public static void ShakeMedium() => Shake(0.25f, 0.18f); // Middel: speler geraakt
    public static void ShakeHeavy()  => Shake(0.35f, 0.25f); // Zwaar: speler dood / game over
}