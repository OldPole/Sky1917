using UnityEngine;

[RequireComponent(typeof(Rigidbody2D),typeof(HealthScript),typeof(WeaponScript))]
public class EnemyScript : MonoBehaviour
{
    public enum Kind { Fighter, Bomber, Observer, HeavyBomber }
    private const float FighterFiringAngle = 22f;
    private const float HeavyBomberFiringAngle = 70f;
    public Kind kind;
    private Rigidbody2D _body;
    private WeaponScript _weapon;
    private float _age;
    private float _startY;
    private bool _spawned;
    private float _nextMark;
    private float _nextShot;

    void Awake() { _body=GetComponent<Rigidbody2D>();_weapon=GetComponent<WeaponScript>(); }
    void Start() { _startY=transform.position.y;_nextShot=Time.time+1.2f;_nextMark=Time.time+2.4f; }

    void Update()
    {
        var game=FlightGame.Instance;
        if(game==null||!game.IsActive) return;
        if(!_spawned)
        {
            if(!GetComponent<Renderer>().IsVisibleFrom(Camera.main))return;
            _spawned=true;
        }
        _age+=Time.deltaTime;
        if(kind==Kind.Observer&&game.Player!=null&&Time.time>=_nextMark)
        {
            _nextMark=Time.time+7;
            game.SpawnFlak(Mathf.Clamp(game.Player.transform.position.x,-12,12));
            FlightFX.Sparks(transform.position,false);
        }
        if(transform.position.x < -18 || Mathf.Abs(transform.position.y)>10) { Destroy(gameObject);return; }
        if(game.Player==null || Time.time<_nextShot)return;
        if(kind==Kind.Bomber)
        {
            _nextShot=Time.time+2.8f;
            game.DropBombs(transform.position + Vector3.down * .6f, 1, new Vector2(-1.4f, -1.3f));
        }
        else if (kind == Kind.HeavyBomber)
        {
            _nextShot = Time.time + 2.35f;
            FireForward(game.Player.transform.position, 3, 8f, 3.8f);
            game.DropBombs(transform.position + Vector3.down * 1.05f, 2, new Vector2(-1.55f, -1.5f));
        }
        else
        {
            _nextShot = Time.time + (kind == Kind.Fighter ? 1.35f : 2.7f);
            if (game.Player.transform.position.x < transform.position.x)
                FireForward(game.Player.transform.position, kind == Kind.Fighter ? 2 : 1, 5f, 1.4f);
        }
    }

    private void FireForward(Vector3 target, int rounds, float spread, float muzzleOffset)
    {
        Vector2 toTarget = target - transform.position;
        float maximumAngle = kind == Kind.HeavyBomber ? HeavyBomberFiringAngle : FighterFiringAngle;
        float halfSpread = (rounds - 1) * .5f * spread;
        float aimLimit = maximumAngle - halfSpread;
        float angle = Mathf.Clamp(Vector2.SignedAngle(Vector2.left, toTarget), -aimLimit, aimLimit);
        Vector3 muzzle = transform.position + Vector3.left * muzzleOffset;
        for (int i = 0; i < rounds; i++)
        {
            float shotAngle = angle - halfSpread + i * spread;
            _weapon.Fire(muzzle, Quaternion.Euler(0f, 0f, shotAngle) * Vector2.left, true, 1, 7.2f);
        }
        FlightGame.Instance.PlaySound(0, kind == Kind.HeavyBomber ? .18f : .09f);
    }

    public void DropBombsOnDestruction()
    {
        if (kind != Kind.Bomber && kind != Kind.HeavyBomber) return;
        int count = kind == Kind.HeavyBomber ? 4 : 2;
        FlightGame.Instance.DropBombs(transform.position + Vector3.down * .65f, count, new Vector2(-1.1f, -1.8f));
    }

    void FixedUpdate()
    {
        var game=FlightGame.Instance;
        if(game==null||!game.IsActive||!_spawned){_body.linearVelocity=Vector2.zero;return;}
        if (kind == Kind.Observer || kind == Kind.HeavyBomber)
        {
            bool heavyBomber = kind == Kind.HeavyBomber;
            float holdX = heavyBomber ? 9.2f : 8.5f;
            float x = heavyBomber || _age < 8 ? Mathf.Clamp((holdX - _body.position.x) * 1.5f, -3.4f, 0f) : -2.7f;
            float y = _startY + Mathf.Sin(_age * (heavyBomber ? 1.05f : 1.8f)) * (heavyBomber ? 2.1f : .9f);
            _body.linearVelocity=new Vector2(x,Mathf.Clamp((y-_body.position.y)*3,-2.5f,2.5f));
        }
        else
        {
            float x=kind==Kind.Bomber?-1.6f:-2.7f;
            float y=_startY+Mathf.Sin(_age*1.7f)*.8f;
            _body.linearVelocity=new Vector2(x,Mathf.Clamp((y-_body.position.y)*3,-2,2));
        }
    }
}
