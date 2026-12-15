using UnityEngine;

// Оружие с задержкой между выстрелами и общим prefab снаряда, как в методичке.
public class WeaponScript : MonoBehaviour
{
    public ShotScript shotPrefab;
    public float shootingRate = .14f;
    private float _cooldown;
    public bool CanAttack => _cooldown <= 0;
    void Update() { _cooldown -= Time.deltaTime; }

    public bool Attack(Vector2 direction, bool enemy, bool twin = false)
    {
        if (!CanAttack || FlightGame.Instance == null || !FlightGame.Instance.IsActive) return false;
        _cooldown = shootingRate;
        Vector3 origin = transform.position + (Vector3)direction.normalized * (enemy ? 1.25f : 1.7f);
        Fire(origin, direction, enemy, twin ? 2 : 1);
        if (twin)
        {
            Vector3 offset = Vector2.Perpendicular(direction).normalized * .32f;
            Fire(origin + offset, direction, enemy);
            Fire(origin - offset, direction, enemy);
        }
        FlightGame.Instance.PlaySound(0, enemy ? .09f : .24f);
        return true;
    }

    public void Fire(Vector3 origin, Vector2 direction, bool enemy, int damage = 1, float speed = 0)
    {
        var game = FlightGame.Instance;
        if (game == null || shotPrefab == null) return;
        ShotScript shot = Instantiate(shotPrefab, origin, Quaternion.identity, game.RuntimeRoot);
        shot.Configure(direction.normalized * (speed > 0 ? speed : enemy ? 6.8f : 23f), enemy, damage, false);
        shot.gameObject.SetActive(true);
    }
}
