using UnityEngine;

public class BossController : MonoBehaviour
{
    public HealthScript[] points=new HealthScript[3];
    private float _age;
    private float _upperFire;
    private float _lowerFire;
    private float _coreFire;
    private float _nextBombs;
    private Vector3 _anchor;
    private bool _entered;
    private const int ArmorUnitsPerHp = 4;
    private const int WeakPointDamageUnits = 2;
    private readonly int[] pendingDamage = new int[3];
    public bool Entered=>_entered;
    public float SupplyDropMaxX { get; private set; }

    public void Initialize(SpriteRenderer airshipArt)
    {
        Vector3[] positions={new Vector3(-5.36f,-2.1f,0),new Vector3(4.27f,-2.1f,0),new Vector3(-.49f,-2.65f,0)};
        for(int i=0;i<3;i++)
        {
            var node=new GameObject(i<2?"Engine_"+(i+1):"Central Command");node.transform.SetParent(transform,false);
            node.transform.localPosition=positions[i];
            node.transform.localScale=Vector3.one*(i<2?1.25f:1.5f);
            var health=node.AddComponent<HealthScript>();health.isEnemy=true;health.boss=this;health.bossPoint=i;
            health.ResetHealth(i < 2 ? 90 : 140);
            node.AddComponent<CircleCollider2D>().radius=.48f;
            node.GetComponent<CircleCollider2D>().isTrigger=true;
            points[i]=health;
        }
        _anchor = new Vector3(7.2f, 2.7f, 0f);
        const float crateClearance = 1.2f;
        float leftEdgeAtAnchor = _anchor.x + (airshipArt.bounds.min.x - transform.position.x);
        SupplyDropMaxX = leftEdgeAtAnchor - crateClearance;
        _upperFire=Time.time+2;_lowerFire=Time.time+3;_coreFire=Time.time+1;
        var hull = new GameObject("Armored Hull");
        hull.transform.SetParent(transform, false);
        hull.transform.localPosition = new Vector3(0, .97f, 0);
        var hit = hull.AddComponent<CapsuleCollider2D>();
        hit.direction = CapsuleDirection2D.Horizontal;
        hit.size = new Vector2(19.4f, 3.85f);
        hit.isTrigger = true;
        hull.AddComponent<BossHull>().boss = this;
    }

    void Update()
    {
        var game=FlightGame.Instance;
        if(game==null||!game.IsActive||game.Player==null)return;
        _age+=Time.deltaTime;
        if(!_entered)
        {
            transform.position=Vector3.MoveTowards(transform.position,_anchor,3*Time.deltaTime);
            if (Vector3.Distance(transform.position, _anchor) < .05f)
            {
                _entered = true;
                _nextBombs = Time.time + 2.2f;
            }
            return;
        }
        transform.position=_anchor+new Vector3(0,Mathf.Sin(_age*.65f)*.6f,0);
        if (Time.time >= _nextBombs)
        {
            _nextBombs = Time.time + 5.4f;
            game.DropBombs(transform.TransformPoint(new Vector3(-2f, -2.9f, 0f)), 3, new Vector2(-2.3f, -1.55f));
        }
        if(!points[0].IsDead&&Time.time>=_upperFire)
        {
            _upperFire=Time.time+1.35f;
            Vector2 aim=((Vector2)game.Player.transform.position-(Vector2)points[0].transform.position).normalized;
            Fire(points[0].transform.position,aim,7.2f);
            Fire(points[0].transform.position,Quaternion.Euler(0,0,6)*aim,7.2f);
            Fire(points[0].transform.position,Quaternion.Euler(0,0,-6)*aim,7.2f);
            game.PlaySound(0, .17f);
        }
        if(!points[1].IsDead&&Time.time>=_lowerFire)
        {
            _lowerFire=Time.time+1.9f;
            for(int a=-42;a<=42;a+=14)Fire(points[1].transform.position,Quaternion.Euler(0,0,a)*Vector2.left,6.1f);
            game.PlaySound(0, .19f);
        }
        if(!points[2].IsDead&&Time.time>=_coreFire)
        {
            bool enginesDown = points[0].IsDead && points[1].IsDead;
            _coreFire=Time.time+(enginesDown ? 1.45f : 3.4f);
            int shotCount = enginesDown ? 11 : 5;
            for(int i=0;i<shotCount;i++)
            {
                float angle=(i-(shotCount-1)*.5f)*17+Mathf.Sin(_age)*10;
                Fire(points[2].transform.position,Quaternion.Euler(0,0,angle)*Vector2.left,5.8f);
            }
            game.PlaySound(0, .22f);
        }
    }

    public void DamageThroughHull(Vector3 impact, int damage)
    {
        int nearest = -1;
        float nearestDistance = float.PositiveInfinity;
        for (int i = 0; i < points.Length; i++)
        {
            if (points[i].IsDead) continue;
            float distance = Mathf.Abs(impact.x - points[i].transform.position.x);
            if (distance >= nearestDistance) continue;
            nearestDistance = distance;
            nearest = i;
        }
        if (nearest < 0) return;
        ApplyArmoredDamage(nearest, damage);
    }

    public void DamageWeakPoint(int index, int damage)
    {
        if (!ApplyArmoredDamage(index, damage * WeakPointDamageUnits))
            FlightFX.Sparks(points[index].transform.position, true);
    }

    private bool ApplyArmoredDamage(int index, int damageUnits)
    {
        pendingDamage[index] += damageUnits;
        int damage = pendingDamage[index] / ArmorUnitsPerHp;
        pendingDamage[index] %= ArmorUnitsPerHp;
        return damage > 0 && points[index].Damage(damage);
    }

    private void Fire(Vector3 origin,Vector2 direction,float speed)
    {
        var game=FlightGame.Instance;
        var shot=Instantiate(game.shotPrefab,origin,Quaternion.identity,game.RuntimeRoot);
        shot.Configure(direction.normalized*speed,true,1,false);shot.gameObject.SetActive(true);
        FlightFX.Sparks(origin,true);
    }

    public void PointDestroyed(int index)
    {
        FlightFX.Explosion(points[index].transform.position,1.5f);
        points[index].GetComponent<Collider2D>().enabled=false;
        FlightGame.Instance.AddScore(index<2?500:2000);
        if (System.Array.TrueForAll(points, point => point.IsDead))
        {
            FlightFX.Explosion(transform.position,4);
            FlightGame.Instance.Victory();
            return;
        }
    }
}
