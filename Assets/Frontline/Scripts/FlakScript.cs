using UnityEngine;

// Место будущего обстрела фиксируется при появлении предупреждения, не следует за игроком.
public class FlakScript : MonoBehaviour
{
    public float warningDuration=3f;
    public float width=2.35f;
    private const int Rows = 2;
    private const int ShotsPerRow = 3;
    private const float RowInterval = .17f;
    private float _age;
    private int _rowsFired;
    private SpriteRenderer _band;
    private TextMesh _sign;
    public bool HasFired => _rowsFired > 0;

    void Start()
    {
        var game=FlightGame.Instance;
        var band=new GameObject("Warning Area");band.transform.SetParent(transform,false);
        _band=band.AddComponent<SpriteRenderer>();_band.sprite=game.whiteSprite;
        band.transform.localScale=new Vector3(width,16,1);_band.sortingOrder=60;
        var sign=new GameObject("Warning Sign");sign.transform.SetParent(transform,false);
        sign.transform.localPosition=new Vector3(0,6.15f,-.1f);
        _sign=sign.AddComponent<TextMesh>();_sign.font=game.titleFont;_sign.fontSize=90;
        _sign.characterSize=.16f;_sign.anchor=TextAnchor.MiddleCenter;_sign.text="!";
        var renderer=sign.GetComponent<MeshRenderer>();renderer.sharedMaterial=_sign.font.material;renderer.sortingOrder=100;
    }

    void Update()
    {
        var game=FlightGame.Instance;
        if(game==null||!game.IsActive)return;
        _age+=Time.deltaTime;
        if (_age < warningDuration)
        {
            float pulse=Mathf.Sin(_age*13)>0?1:.3f;
            _band.color=new Color(.65f,.15f,.06f,.1f+.07f*pulse);
            _sign.color=new Color(.7f,.1f,.04f,.65f+.35f*pulse);
            return;
        }

        float timeSinceLaunch = _age - warningDuration;
        while (_rowsFired < Rows && timeSinceLaunch >= _rowsFired * RowInterval)
        {
            if (_rowsFired == 0) _sign.gameObject.SetActive(false);
            FireRow(game);
            _rowsFired++;
        }
        _band.color = new Color(.95f, .46f, .16f, Mathf.Max(0f, .26f - timeSinceLaunch * .22f));
        if (timeSinceLaunch >= 1.25f) Destroy(gameObject);
    }

    private void FireRow(FlightGame game)
    {
        game.PlaySound(3, .33f);
        for (int i = 0; i < ShotsPerRow; i++)
        {
            float x = transform.position.x + (i - (ShotsPerRow - 1) * .5f) * width * .34f;
            var origin = new Vector3(x, -7.5f, 0f);
            var shot = Instantiate(game.shotPrefab, origin, Quaternion.identity, game.RuntimeRoot);
            shot.Configure(Vector2.up * 15f, true, 1, false);
            shot.gameObject.SetActive(true);
        }
    }
}
