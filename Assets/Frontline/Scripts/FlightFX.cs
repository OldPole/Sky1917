using UnityEngine;

public class FlightFX : MonoBehaviour
{
    private Vector2 _velocity;
    private float _life;
    private float _duration;
    private bool _grow;
    private SpriteRenderer _sprite;
    private Color _color;

    void Update()
    {
        _life+=Time.deltaTime;
        if(_life>=_duration){Destroy(gameObject);return;}
        transform.position+=(Vector3)_velocity*Time.deltaTime;
        if(_grow)transform.localScale+=Vector3.one*Time.deltaTime*1.8f;
        _sprite.color=new Color(_color.r,_color.g,_color.b,_color.a*(1-_life/_duration));
    }

    static void Particle(Vector3 position,Vector2 velocity,float size,Color color,float lifetime,bool grow)
    {
        var game=FlightGame.Instance;if(game==null||game.RuntimeRoot==null)return;
        var go=new GameObject("Ink Particle");go.transform.SetParent(game.RuntimeRoot,false);go.transform.position=position;
        go.transform.localScale=Vector3.one*size;
        var sr=go.AddComponent<SpriteRenderer>();sr.sprite=grow?game.cloudSprite:game.sparkSprite;sr.sortingOrder=70;sr.color=color;
        var fx=go.AddComponent<FlightFX>();fx._velocity=velocity;fx._duration=lifetime;fx._grow=grow;fx._sprite=sr;fx._color=color;
    }

    public static void Sparks(Vector3 position,bool hit)
    {
        for(int i=0;i<5;i++)Particle(position,Random.insideUnitCircle*2,.12f,hit?new Color(1,.66f,.2f):new Color(.8f,.85f,.79f),.24f,false);
    }

    public static void Explosion(Vector3 position,float size,bool sound=true)
    {
        for(int i=0;i<10;i++)Particle(position,Random.insideUnitCircle*2.2f,.2f*size,new Color(.9f,.43f,.12f),.45f,false);
        for(int i=0;i<4;i++)Particle(position,Random.insideUnitCircle*.6f+Vector2.up*.3f,.7f*size,new Color(.17f,.16f,.13f,.72f),1.5f,true);
        if(sound&&FlightGame.Instance!=null)FlightGame.Instance.PlaySound(1,Mathf.Min(.6f,.2f*size));
    }
}
