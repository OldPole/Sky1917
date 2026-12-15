using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(HealthScript), typeof(WeaponScript))]
public class PlayerScript : MonoBehaviour
{
    public const float ShieldDuration = 7f;
    public const float TwinFireDuration = 7f;
    public float speed = 6.4f;
    private Rigidbody2D _body;
    private WeaponScript _weapon;
    private Vector2 _movement;
    private float _shieldUntil;
    private float _twinUntil;
    private float _dodgeUntil;
    private float _nextDodge;
    private SpriteRenderer _shield;
    public bool IsProtected => Time.time < _shieldUntil || Time.time < _dodgeUntil;
    public float ShieldRemaining => Mathf.Max(0,_shieldUntil-Time.time);
    public float TwinRemaining => Mathf.Max(0,_twinUntil-Time.time);
    public float DodgeCooldown => Mathf.Max(0,_nextDodge-Time.time);

    void Awake()
    {
        _body=GetComponent<Rigidbody2D>(); _weapon=GetComponent<WeaponScript>();
    }

    void Start()
    {
        var go=new GameObject("Shield");go.transform.SetParent(transform,false);
        _shield=go.AddComponent<SpriteRenderer>();_shield.sprite=FlightGame.Instance.ringSprite;
        _shield.sortingOrder=45;go.transform.localScale=new Vector3(3.2f/transform.localScale.x,1.9f/transform.localScale.y,1);
        _shield.color=new Color(.52f,.77f,.83f,.7f);
    }

    void Update()
    {
        var game=FlightGame.Instance;
        if(game==null || !game.IsActive) { _movement=Vector2.zero; return; }
        var keys=Keyboard.current;
        if(keys!=null)
        {
            _movement=new Vector2((keys.dKey.isPressed||keys.rightArrowKey.isPressed?1:0)-(keys.aKey.isPressed||keys.leftArrowKey.isPressed?1:0),
                (keys.wKey.isPressed||keys.upArrowKey.isPressed?1:0)-(keys.sKey.isPressed||keys.downArrowKey.isPressed?1:0));
            _movement=Vector2.ClampMagnitude(_movement,1);
            if((keys.leftShiftKey.wasPressedThisFrame||keys.rightShiftKey.wasPressedThisFrame)&&Time.time>=_nextDodge)
            { _dodgeUntil=Time.time+.4f;_nextDodge=Time.time+3.5f; FlightFX.Sparks(transform.position,false); }
        }
        if (keys != null && keys.spaceKey.isPressed)
            _weapon.Attack(Vector2.right, false, Time.time < _twinUntil);
        transform.rotation=Quaternion.Euler(0,0,_movement.y*5);
        if(_shield!=null) _shield.enabled=IsProtected;
    }

    void FixedUpdate()
    {
        if(FlightGame.Instance==null || !FlightGame.Instance.IsActive){_body.linearVelocity=Vector2.zero;return;}
        _body.linearVelocity=_movement*speed*(Time.time<_dodgeUntil?1.55f:1);
        Vector2 position=_body.position;
        position.x=Mathf.Clamp(position.x,-13.85f,13.6f);position.y=Mathf.Clamp(position.y,-6.1f,6.3f);
        _body.position=position;
    }

    public void Collect(PickupScript.Kind type)
    {
        if(type==PickupScript.Kind.Repair) GetComponent<HealthScript>().Repair(2);
        else if(type==PickupScript.Kind.Shield) _shieldUntil=Time.time+ShieldDuration;
        else _twinUntil=Time.time+TwinFireDuration;
        FlightGame.Instance.PlaySound(2,.5f); FlightFX.Sparks(transform.position,false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var enemy=other.GetComponent<EnemyScript>();
        if(enemy!=null)
        {
            GetComponent<HealthScript>().Damage(1);
            enemy.GetComponent<HealthScript>().Damage(5);
        }
        if(other.GetComponent<BossHull>()!=null) GetComponent<HealthScript>().Damage(1);
    }
}
