using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class ShotScript : MonoBehaviour
{
    public bool isEnemyShot;
    public int damage = 1;
    public bool isBomb;
    public Vector2 velocity;
    private Rigidbody2D _body;
    private float _age;
    private bool _used;

    void Awake() { _body = GetComponent<Rigidbody2D>(); }

    public void Configure(Vector2 motion, bool enemy, int amount, bool bomb)
    {
        const float enemyBulletSpeedMultiplier = 1.18f;
        velocity = enemy && !bomb ? motion * enemyBulletSpeedMultiplier : motion;
        isEnemyShot = enemy;
        damage = amount;
        isBomb = bomb;
        var game = FlightGame.Instance;
        var sr = GetComponent<SpriteRenderer>();
        sr.sprite = bomb ? game.bombSprite : game.bulletSprite;
        sr.color = enemy ? new Color(1,.48f,.2f) : new Color(1,.92f,.64f);
        transform.localScale = bomb ? new Vector3(.93f,.93f,1) : new Vector3(1.05f,1.05f,1);
        GetComponent<BoxCollider2D>().size=bomb?new Vector2(.55f,.95f):new Vector2(.55f,.16f);
        transform.rotation = Quaternion.Euler(0,0,Mathf.Atan2(motion.y,motion.x)*Mathf.Rad2Deg+(bomb?90:0));
    }

    void FixedUpdate()
    {
        if (FlightGame.Instance == null || !FlightGame.Instance.IsActive) { _body.linearVelocity = Vector2.zero; return; }
        if (isBomb) velocity.y -= 1.8f * Time.fixedDeltaTime;
        _body.linearVelocity = velocity;
    }

    void Update()
    {
        if (FlightGame.Instance == null || !FlightGame.Instance.IsActive) return;
        _age += Time.deltaTime;
        if (isBomb)
        {
            transform.Rotate(0,0,50 * Time.deltaTime);
            if (_age > 1.6f && !_used) { Burst(); return; }
        }
        if (_age > 6 || Mathf.Abs(transform.position.x) > 22 || Mathf.Abs(transform.position.y) > 12) Destroy(gameObject);
    }

    void Burst()
    {
        _used = true;
        var game=FlightGame.Instance;
        FlightFX.Explosion(transform.position,.6f,false);
        for(int i=0;i<8;i++)
        {
            var shot=Instantiate(game.shotPrefab,transform.position,Quaternion.identity,game.RuntimeRoot);
            float angle=i*Mathf.PI/4;
            shot.Configure(new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*4.2f,true,1,false);
            shot.gameObject.SetActive(true);
        }
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (_used || FlightGame.Instance == null || !FlightGame.Instance.IsActive) return;
        if (!isEnemyShot && other.TryGetComponent<BossHull>(out var hull))
        {
            _used = true;
            hull.Hit(transform.position, damage);
            Destroy(gameObject);
            return;
        }
        var target=other.GetComponent<HealthScript>();
        if (target == null || target.isEnemy == isEnemyShot || target.IsDead) return;
        _used = true;
        if (target.boss != null)
            target.boss.DamageWeakPoint(target.bossPoint, damage);
        else
            target.Damage(damage);
        Destroy(gameObject);
    }
}
