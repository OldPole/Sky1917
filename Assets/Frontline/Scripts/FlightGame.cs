using UnityEngine;
using UnityEngine.InputSystem;

public class FlightGame : MonoBehaviour
{
    public enum Phase { Menu, Flight, Boss, Defeat, Victory }
    public static FlightGame Instance { get; private set; }
    public Phase State { get; private set; }
    public bool Paused { get; private set; }
    public bool IsActive => !Paused&&(State==Phase.Flight||State==Phase.Boss);
    public bool BossCheckpoint { get; private set; }
    public PlayerScript Player { get; private set; }
    public BossController Boss { get; private set; }
    public HealthScript MidbossHealth { get; private set; }
    public Transform RuntimeRoot { get; private set; }
    public int Score { get; private set; }
    public float Elapsed { get; private set; }
    [Min(10)] public float levelDuration=240;
    public PlayerScript playerPrefab;
    public EnemyScript[] enemyPrefabs;
    public EnemyScript heavyBomberPrefab;
    public ShotScript shotPrefab;
    public PickupScript pickupPrefab;
    public Sprite zeppelinSprite,whiteSprite,ringSprite,targetSprite,bulletSprite,bombSprite,cloudSprite,sparkSprite;
    public Sprite[] pickupSprites;
    public Sprite aerostatSprite;
    public Font titleFont,bodyFont;
    public GameObject menuArt;
    public AudioClip[] sounds;
    public AudioClip engineSound;
    public AudioClip flightMusic;
    public AudioClip bossMusic;
    private AudioSource _audio;
    private AudioSource _engine;
    private AudioSource _music;
    private float _nextWave,_nextDrop,_nextFlak;
    private float _nextRepairDrop;
    private const float BossPickupIntervalReduction = 2.5f;
    private float _nextAerostat;
    private bool _midbossSpawned;
    private int _wave;
    private PickupScript.Kind _nextTimedPickup;
    private int _checkpointScore;
    private bool _sound=true;
    public bool SoundEnabled=>_sound;
    public void ToggleSound(){_sound=!_sound;}

    void Awake()
    {
        Instance=this;Application.runInBackground=true;
        _audio=gameObject.AddComponent<AudioSource>();_audio.spatialBlend=0;
        _engine = gameObject.AddComponent<AudioSource>();
        _engine.clip = engineSound;
        _engine.loop = true;
        _engine.volume = 0;
        if (engineSound != null) _engine.Play();
        _music = gameObject.AddComponent<AudioSource>();
        _music.loop = true;
        _music.playOnAwake = false;
    }
    // OnEnable восстанавливает singleton и после перекомпиляции скриптов во время Play.
    void OnEnable(){Instance=this;if(Application.isPlaying&&GetComponent<FlightUI>()==null)gameObject.AddComponent<FlightUI>();}
    void Start(){if(GetComponent<FlightUI>()==null)gameObject.AddComponent<FlightUI>();ShowMenu();}
    void OnDestroy(){if(Instance==this)Instance=null;Time.timeScale=1;}

    void Update()
    {
        var keys=Keyboard.current;
        if(keys!=null&&keys.escapeKey.wasPressedThisFrame&&(State==Phase.Flight||State==Phase.Boss))TogglePause();
        UpdateAudio();
        if(!IsActive)return;
        Elapsed+=Time.deltaTime;
        if(State==Phase.Flight)
        {
            if (!_midbossSpawned && heavyBomberPrefab != null && Elapsed >= levelDuration * .5f)
                SpawnMidboss();
            bool midbossActive = MidbossHealth != null && !MidbossHealth.IsDead;
            if (Elapsed >= levelDuration && !midbossActive)
                BeginBoss();
            else if (!midbossActive && Elapsed >= _nextWave)
            {
                SpawnWave();
                _nextWave=Elapsed+Mathf.Lerp(6.5f,4.5f,Elapsed/levelDuration);
            }
        }
        if (aerostatSprite != null && Elapsed >= _nextAerostat)
        {
            SpawnAerostat(Random.Range(-4.8f, 5f));
            _nextAerostat = Elapsed + Random.Range(11f, 16f);
        }
        if (Elapsed >= _nextDrop)
        {
            SpawnDrop(_nextTimedPickup);
            _nextTimedPickup = _nextTimedPickup == PickupScript.Kind.Shield ? PickupScript.Kind.TwinFire : PickupScript.Kind.Shield;
            _nextDrop = Elapsed + NextPickupInterval();
        }
        UpdateRepairDrops();
        if(Elapsed>=_nextFlak){SpawnFlak();_nextFlak=Elapsed+(State==Phase.Boss?12:Mathf.Lerp(15,10,Elapsed/levelDuration));}
    }

    private float NextPickupInterval()
    {
        float interval = Random.Range(17f, 19f);
        return State == Phase.Boss ? interval - BossPickupIntervalReduction : interval;
    }

    private void UpdateRepairDrops()
    {
        var health = Player != null ? Player.GetComponent<HealthScript>() : null;
        if (health == null || health.IsDead || health.Hp >= health.maxHp)
        {
            _nextRepairDrop = 0f;
            return;
        }

        if (_nextRepairDrop == 0f)
        {
            _nextRepairDrop = Elapsed + NextPickupInterval();
            return;
        }

        if (Elapsed < _nextRepairDrop) return;
        SpawnDrop(PickupScript.Kind.Repair);
        _nextRepairDrop = Elapsed + NextPickupInterval();
    }

    private void UpdateAudio()
    {
        _engine.volume = _sound && IsActive ? .12f : 0f;
        AudioClip requested = null;
        if (State == Phase.Flight) requested = flightMusic;
        if (State == Phase.Boss) requested = bossMusic;
        if (_music.clip != requested)
        {
            _music.Stop();
            _music.clip = requested;
            if (requested != null) _music.Play();
        }
        _music.volume = !_sound ? 0f : Paused ? .055f : State == Phase.Boss ? .15f : .17f;
    }

    void ResetWorld()
    {
        Time.timeScale=1;Paused=false;
        if(RuntimeRoot!=null){RuntimeRoot.gameObject.SetActive(false);Destroy(RuntimeRoot.gameObject);}
        RuntimeRoot=new GameObject("Runtime Flight").transform;
        Boss=null;Player=null;MidbossHealth=null;_midbossSpawned=false;
    }

    public void StartFlight()
    {
        ResetWorld();BossCheckpoint=false;Score=0;Elapsed=0;_wave=0;
        State=Phase.Flight;menuArt.SetActive(false);
        SpawnPlayer();_nextWave=3;_nextDrop=7;_nextFlak=17;_nextAerostat=12;
    }

    void SpawnPlayer()
    {
        _nextRepairDrop = 0f;
        _nextTimedPickup = PickupScript.Kind.Shield;
        Player=Instantiate(playerPrefab,new Vector3(-10,0,0),Quaternion.identity,RuntimeRoot);
        Player.gameObject.SetActive(true);Player.GetComponent<HealthScript>().ResetHealth(5);
    }

    public void ShowMenu()
    {
        ResetWorld();State=Phase.Menu;BossCheckpoint=false;menuArt.SetActive(true);
    }

    void SpawnWave()
    {
        _wave++;
        int count=Elapsed<40?2:3;
        int kind=Elapsed<35?0:Elapsed<80?(_wave%3==0?1:0):_wave%3;
        if(kind==1)count=1;
        float lane=Random.Range(-3.8f,3.8f);
        for(int i=0;i<count;i++)
        {
            float y=Mathf.Clamp(lane+(i-(count-1)*.5f)*2.25f,-5.6f,5.6f);
            var enemy=Instantiate(enemyPrefabs[kind],new Vector3(16.55f+i*.25f,y,0),Quaternion.identity,RuntimeRoot);
            enemy.gameObject.SetActive(true);
        }
    }

    private void SpawnMidboss()
    {
        _midbossSpawned = true;
        var enemy = Instantiate(heavyBomberPrefab, new Vector3(18.75f, 1f, 0f), Quaternion.identity, RuntimeRoot);
        MidbossHealth = enemy.GetComponent<HealthScript>();
        enemy.gameObject.SetActive(true);
    }

    public void DropBombs(Vector3 center, int count, Vector2 velocity)
    {
        for (int i = 0; i < count; i++)
        {
            float offset = i - (count - 1) * .5f;
            var bomb = Instantiate(shotPrefab, center + Vector3.right * (offset * .82f), Quaternion.identity, RuntimeRoot);
            bomb.Configure(velocity + Vector2.right * (offset * .85f), true, 1, true);
            bomb.gameObject.SetActive(true);
        }
    }

    public Aerostat SpawnAerostat(float altitude)
    {
        var balloon = new GameObject("German Observation Balloon");
        balloon.transform.SetParent(RuntimeRoot, false);
        balloon.transform.position = new Vector3(19f, altitude, 0f);
        var renderer = balloon.AddComponent<SpriteRenderer>();
        renderer.sprite = aerostatSprite;
        renderer.sharedMaterial = playerPrefab.GetComponent<SpriteRenderer>().sharedMaterial;
        renderer.sortingOrder = 24;
        float scale = 3.7f / aerostatSprite.bounds.size.x;
        balloon.transform.localScale = new Vector3(scale, scale, 1);
        var hitbox = balloon.AddComponent<CapsuleCollider2D>();
        hitbox.direction = CapsuleDirection2D.Horizontal;
        hitbox.size = new Vector2(3.35f / scale, 1.05f / scale);
        hitbox.offset = new Vector2(0, .22f / scale);
        hitbox.isTrigger = true;
        var body = balloon.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.useFullKinematicContacts = true;
        balloon.AddComponent<HealthScript>();
        return balloon.AddComponent<Aerostat>();
    }

    private void SpawnDrop(PickupScript.Kind kind)
    {
        var camera = Camera.main;
        float rightEdge = Boss == null ? .70f : camera.WorldToViewportPoint(Vector3.right * Boss.SupplyDropMaxX).x;
        float screenX = Random.Range(.15f, Mathf.Min(.70f, rightEdge));
        float worldX = camera.ViewportToWorldPoint(new Vector3(screenX, .5f, camera.nearClipPlane)).x;
        // Keep the box reachable while it drifts left, including on ultrawide displays.
        float x = Mathf.Clamp(worldX, -11.5f, 7.25f);
        var pickup = Instantiate(pickupPrefab, new Vector3(x, 7.2f, 0f), Quaternion.identity, RuntimeRoot);
        pickup.kind = kind;
        pickup.GetComponent<SpriteRenderer>().sprite = pickupSprites[(int)pickup.kind];
        pickup.gameObject.SetActive(true);
    }

    public FlakScript SpawnFlak(float? x=null)
    {
        float target=x??(Player!=null?Player.transform.position.x+Random.Range(-1f,1f):0);
        var go=new GameObject("AA Warning");go.transform.SetParent(RuntimeRoot,false);
        go.transform.position=new Vector3(Mathf.Clamp(target,-12,12),0,0);
        return go.AddComponent<FlakScript>();
    }

    public void BeginBoss()
    {
        if (State != Phase.Flight) return;
        _checkpointScore = Score;
        foreach (var aircraft in RuntimeRoot.GetComponentsInChildren<EnemyScript>())
        {
            aircraft.gameObject.SetActive(false);
            Destroy(aircraft.gameObject);
        }
        StartBossEncounter();
    }

    private void StartBossEncounter()
    {
        State = Phase.Boss;
        BossCheckpoint = true;
        _nextDrop -= BossPickupIntervalReduction;
        if (_nextRepairDrop > 0f)
            _nextRepairDrop = Mathf.Max(Elapsed, _nextRepairDrop - BossPickupIntervalReduction);
        CreateBoss();
    }

    void CreateBoss()
    {
        var go=new GameObject("Armored Zeppelin");go.transform.SetParent(RuntimeRoot,false);go.transform.position=new Vector3(23,3,0);
        go.transform.localScale = Vector3.one * .8f;
        var visual=new GameObject("Airship Illustration");visual.transform.SetParent(go.transform,false);
        var sr=visual.AddComponent<SpriteRenderer>();sr.sprite=zeppelinSprite;sr.sharedMaterial=playerPrefab.GetComponent<SpriteRenderer>().sharedMaterial;sr.sortingOrder=20;
        float scale=20f/zeppelinSprite.bounds.size.x;visual.transform.localScale=Vector3.one*scale;
        Boss=go.AddComponent<BossController>();Boss.Initialize(sr);
    }

    public void RetryBoss()
    {
        ResetWorld();
        Score = _checkpointScore;
        Elapsed = levelDuration;
        SpawnPlayer();
        Player.GetComponent<Rigidbody2D>().position = new Vector2(-12f, -3.5f);
        Player.transform.position = new Vector3(-12f, -3.5f, 0f);
        _nextDrop = Elapsed + 7f;
        _nextFlak = Elapsed + 9f;
        _nextAerostat = Elapsed + 10f;
        StartBossEncounter();
    }

    public void Defeat(){State=Phase.Defeat;Paused=false;Time.timeScale=1;}
    public void Victory(){State=Phase.Victory;Paused=false;Time.timeScale=1;}
    public void AddScore(int amount){Score+=amount;}
    public void TogglePause(){Paused=!Paused;Time.timeScale=Paused?0:1;}
    public void PlaySound(int index,float volume)
    {
        if(_sound&&sounds!=null&&index>=0&&index<sounds.Length&&sounds[index]!=null)_audio.PlayOneShot(sounds[index],volume);
    }

    public void Quit()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying=false;
        #else
        Application.Quit();
        #endif
    }
}
