using UnityEngine;

// Общий компонент здоровья из методички: используется самолётами и узлами босса.
public class HealthScript : MonoBehaviour
{
    public int maxHp = 5;
    public bool isEnemy;
    public bool invulnerable;
    public int scoreAward;
    public int Hp { get; private set; }
    public bool IsDead => Hp <= 0;
    public BossController boss;
    public int bossPoint = -1;
    private float _safeUntil;
    private SpriteRenderer _sprite;
    private Color _original;

    void Awake()
    {
        Hp = maxHp;
        _sprite = GetComponent<SpriteRenderer>();
        if (_sprite != null) _original = _sprite.color;
    }

    public void ResetHealth(int maximum)
    {
        maxHp = maximum; Hp = maximum; _safeUntil = 0;
    }

    public bool Damage(int amount)
    {
        var game = FlightGame.Instance;
        if (amount <= 0 || IsDead || game == null || !game.IsActive) return false;
        var pilot = GetComponent<PlayerScript>();
        if (invulnerable || Time.time < _safeUntil || (pilot != null && pilot.IsProtected))
        {
            if (invulnerable) FlightFX.Sparks(transform.position, false);
            return false;
        }
        Hp = Mathf.Max(0, Hp - amount);
        if (!isEnemy) _safeUntil = Time.time + 1.35f;
        if (Hp == 0)
        {
            if (boss != null) boss.PointDestroyed(bossPoint);
            else if (isEnemy)
            {
                var enemy = GetComponent<EnemyScript>();
                if (enemy != null) enemy.DropBombsOnDestruction();
                FlightFX.Explosion(transform.position, 1.1f);
                game.AddScore(scoreAward > 0 ? scoreAward : enemy?.kind == EnemyScript.Kind.Bomber ? 250 : 100);
                Destroy(gameObject);
            }
            else { FlightFX.Explosion(transform.position, 1.7f); game.Defeat(); }
        }
        else FlightFX.Sparks(transform.position, isEnemy);
        return true;
    }

    public void Repair(int amount) { if (!IsDead) Hp = Mathf.Min(maxHp, Hp + amount); }

    void Update()
    {
        if (_sprite != null && !isEnemy)
            _sprite.color = Time.time < _safeUntil && Mathf.Sin(Time.time * 38) > 0
                ? new Color(1, 1, 1, .38f) : _original;
    }
}
