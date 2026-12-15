using UnityEngine;

public class BossHull : MonoBehaviour
{
    public BossController boss;

    public void Hit(Vector3 position, int damage)
    {
        FlightFX.Sparks(position, true);
        boss.DamageThroughHull(position, damage);
    }
}
