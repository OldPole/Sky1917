using UnityEngine;

public class PickupScript : MonoBehaviour
{
    public enum Kind { Repair, Shield, TwinFire }
    public Kind kind;
    private float _age;
    private float _startX;
    void Start(){_startX=transform.position.x;}
    void Update()
    {
        if(FlightGame.Instance==null||!FlightGame.Instance.IsActive)return;
        _age+=Time.deltaTime;
        Vector3 p=transform.position;p.x=_startX+Mathf.Sin(_age*1.7f)*.35f-_age*.17f;p.y-=.6f*Time.deltaTime;transform.position=p;
        if(p.y < -8 || _age > 25)Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        var player=other.GetComponent<PlayerScript>();
        if(player!=null&&FlightGame.Instance.IsActive){player.Collect(kind);Destroy(gameObject);}
    }
}
