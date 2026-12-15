using UnityEngine;

[RequireComponent(typeof(HealthScript), typeof(Collider2D))]
public class Aerostat : MonoBehaviour
{
    private float age;
    private float altitude;
    private HealthScript health;

    void Awake()
    {
        altitude = transform.position.y;
        health = GetComponent<HealthScript>();
        health.isEnemy = true;
        health.scoreAward = 150;
        health.ResetHealth(12);
    }

    void Update()
    {
        if (FlightGame.Instance == null || !FlightGame.Instance.IsActive) return;
        age += Time.deltaTime;
        Vector3 position = transform.position;
        position.x -= 2.65f * Time.deltaTime;
        position.y = altitude + Mathf.Sin(age * 1.1f) * .42f;
        transform.position = position;
        if (position.x < -20f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (FlightGame.Instance == null || !FlightGame.Instance.IsActive || health.IsDead) return;
        if (!other.TryGetComponent<PlayerScript>(out var player)) return;
        player.GetComponent<HealthScript>().Damage(1);
        health.Damage(health.Hp);
    }
}
