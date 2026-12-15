using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

// Обычный Canvas uGUI: кнопки, состояния наведения, фокус и масштабирование.
public class FlightUI:MonoBehaviour
{
    FlightGame game;
    RectTransform board;
    GameObject menu,hud,dialog,stage,boss,midboss;
    Text soundText,statusText,scoreText,resultScore;
    Image[] health=new Image[5],bossHealth=new Image[3];
    Image stageFill,midbossFill;
    Image shieldTime, fireTime;
    Button primary,secondary,back;
    Text primaryText;
    Sprite panelSprite,buttonSprite;
    FlightGame.Phase lastPhase=(FlightGame.Phase)(-1);
    bool lastPaused;

    public Button PlayButton {get;private set;}

    void Start()
    {
        game=GetComponent<FlightGame>();
        var canvasObject=new GameObject("Interface",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform,false);
        var canvas=canvasObject.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=200;
        var scaler=canvasObject.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1600,900);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        board=new GameObject("Layout",typeof(RectTransform)).GetComponent<RectTransform>();board.SetParent(canvasObject.transform,false);
        board.anchorMin=board.anchorMax=new Vector2(.5f,.5f);board.pivot=new Vector2(.5f,.5f);board.sizeDelta=new Vector2(1600,900);
        if(EventSystem.current==null)
        {
            var events=new GameObject("Input Events",typeof(EventSystem),typeof(InputSystemUIInputModule));events.transform.SetParent(transform,false);
            events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }
        panelSprite=Rounded(new Color(.13f,.16f,.13f,.96f),new Color(.41f,.45f,.35f));
        buttonSprite=Rounded(Color.white,Color.white);

        menu=Group("Menu",board);
        Picture("Panel",menu.transform,new Rect(90,220,510,395),panelSprite,Color.white);
        PlayButton=Button("Play",menu.transform,new Rect(125,255,440,83),"Играть",()=>game.StartFlight(),out _);
        Button("Sound",menu.transform,new Rect(125,368,440,83),"Звук: включён",()=>game.ToggleSound(),out soundText);
        Button("Quit",menu.transform,new Rect(125,481,440,83),"Выйти",()=>game.Quit(),out _);

        hud=Group("HUD",board);
        Picture("Backing",hud.transform,new Rect(28,22,1544,78),null,new Color(.075f,.10f,.08f,.93f));
        Label("Hull",hud.transform,new Rect(44,37,110,42),"Корпус",21);
        for(int i=0;i<5;i++)health[i]=Picture("Hull "+i,hud.transform,new Rect(163+i*29,48,21,23),null,Color.white);
        scoreText=Label("Score",hud.transform,new Rect(1265,37,290,42),"Очки: 0",21);
        stage=Group("Stage",hud.transform);
        Picture("Track",stage.transform,new Rect(550,58,480,7),null,new Color(.3f,.34f,.28f));
        stageFill=Picture("Progress",stage.transform,new Rect(550,58,480,7),null,new Color(.87f,.80f,.55f));
        stageFill.type=Image.Type.Filled;stageFill.fillMethod=Image.FillMethod.Horizontal;stageFill.fillOrigin=0;
        midboss = Group("Heavy Bomber HUD", hud.transform);
        Label("Heavy Bomber", midboss.transform, new Rect(550, 30, 480, 31), "Zeppelin-Staaken R.VI", 18);
        Picture("Track", midboss.transform, new Rect(550, 74, 480, 8), null, new Color(.28f, .32f, .25f));
        midbossFill = Picture("Health", midboss.transform, new Rect(550, 74, 480, 8), null, new Color(.94f, .55f, .23f));
        midbossFill.type = Image.Type.Filled;
        midbossFill.fillMethod = Image.FillMethod.Horizontal;
        midbossFill.fillOrigin = 0;
        boss=Group("Boss",hud.transform);
        for(int i=0;i<3;i++)
        {
            float x=470+i*232;
            Label("Target "+i,boss.transform,new Rect(x,30,210,31),i<2?"Двигатель "+(i+1):"Рубка",18);
            Picture("Track "+i,boss.transform,new Rect(x,74,210,8),null,new Color(.28f,.32f,.25f));
            bossHealth[i]=Picture("Health "+i,boss.transform,new Rect(x,74,210,8),null,Color.white);
            bossHealth[i].type=Image.Type.Filled;bossHealth[i].fillMethod=Image.FillMethod.Horizontal;bossHealth[i].fillOrigin=0;
        }

        dialog=Group("Dialog",board);
        Picture("Dim",dialog.transform,new Rect(-2000,-2000,5600,4900),null,new Color(.035f,.055f,.04f,.67f),true);
        Picture("Panel",dialog.transform,new Rect(440,185,720,540),panelSprite,Color.white);
        statusText=Label("Status",dialog.transform,new Rect(470,218,660,73),"Пауза",38,true);
        resultScore=Label("Result Score",dialog.transform,new Rect(470,300,660,44),"Очки: 0",24);
        primary=Button("Primary",dialog.transform,new Rect(565,378,470,76),"Продолжить",PrimaryAction,out primaryText);
        secondary=Button("Restart",dialog.transform,new Rect(565,480,470,76),"Заново",()=>game.StartFlight(),out _);
        back=Button("Back",dialog.transform,new Rect(565,582,470,76),"В меню",()=>game.ShowMenu(),out _);
        Refresh();
    }

    void Update(){if(game!=null&&board!=null)Refresh();}
    void PrimaryAction()
    {
        if(game.Paused)game.TogglePause();
        else if(game.State==FlightGame.Phase.Defeat&&game.BossCheckpoint)game.RetryBoss();
        else game.StartFlight();
    }
    void Refresh()
    {
        bool isMenu=game.State==FlightGame.Phase.Menu;
        bool isDialog=game.Paused||game.State==FlightGame.Phase.Defeat||game.State==FlightGame.Phase.Victory;
        menu.SetActive(isMenu);hud.SetActive(!isMenu);dialog.SetActive(isDialog);
        soundText.text=game.SoundEnabled?"Звук: включён":"Звук: выключен";
        scoreText.text="Очки: "+game.Score;
        int hp=game.Player!=null?game.Player.GetComponent<HealthScript>().Hp:0;
        for(int i=0;i<5;i++)health[i].color=i<hp?new Color(.88f,.8f,.53f):new Color(.27f,.30f,.25f);
        if (shieldTime == null) shieldTime = CreatePickupBar("Shield", "Щит", 37f, new Color(.52f, .77f, .83f));
        if (fireTime == null) fireTime = CreatePickupBar("Fire", "Огонь", 63f, new Color(.94f, .67f, .31f));
        UpdatePickupBar(shieldTime, game.Player != null && hp > 0 ? game.Player.ShieldRemaining : 0f, PlayerScript.ShieldDuration);
        UpdatePickupBar(fireTime, game.Player != null && hp > 0 ? game.Player.TwinRemaining : 0f, PlayerScript.TwinFireDuration);
        var heavyBomber = game.MidbossHealth;
        bool showMidboss = game.State == FlightGame.Phase.Flight && heavyBomber != null && !heavyBomber.IsDead;
        midboss.SetActive(showMidboss);
        if (showMidboss) midbossFill.fillAmount = (float)heavyBomber.Hp / heavyBomber.maxHp;
        stage.SetActive(game.State == FlightGame.Phase.Flight && !showMidboss);
        stageFill.fillAmount = Mathf.Clamp01(game.Elapsed / game.levelDuration);
        boss.SetActive(game.Boss!=null);
        if(game.Boss!=null)for(int i=0;i<3;i++)
        {
            var h=game.Boss.points[i];bossHealth[i].fillAmount=(float)h.Hp/h.maxHp;
            bossHealth[i].color=h.invulnerable?new Color(.43f,.47f,.42f):new Color(.94f,.55f,.23f);
        }
        if(game.State!=lastPhase||game.Paused!=lastPaused)
        {
            bool retry=game.Paused||(game.State==FlightGame.Phase.Defeat&&game.BossCheckpoint);
            statusText.text=game.Paused?"Пауза":game.State==FlightGame.Phase.Victory?"Победа":"Самолёт сбит";
            resultScore.gameObject.SetActive(!game.Paused);resultScore.text="Очки: "+game.Score;
            primaryText.text=game.Paused?"Продолжить":game.State==FlightGame.Phase.Defeat&&game.BossCheckpoint?"Повторить бой":"Играть снова";
            secondary.gameObject.SetActive(retry);
            back.GetComponent<RectTransform>().anchoredPosition=new Vector2(565,-(retry?582:480));
            if(EventSystem.current!=null)EventSystem.current.SetSelectedGameObject(isMenu?PlayButton.gameObject:isDialog?primary.gameObject:null);
            lastPhase=game.State;lastPaused=game.Paused;
        }
    }

    Image CreatePickupBar(string name, string caption, float y, Color color)
    {
        var group = Group(name + " Timer", hud.transform);
        Label("Caption", group.transform, new Rect(305, y - 2, 56, 21), caption, 15);
        var track = new Rect(367, y + 5, 76, 8);
        Picture("Track", group.transform, track, null, new Color(.28f, .32f, .25f));
        var fill = Picture("Remaining", group.transform, track, null, color);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = 0;
        group.SetActive(false);
        return fill;
    }

    static void UpdatePickupBar(Image fill, float remaining, float duration)
    {
        fill.transform.parent.gameObject.SetActive(remaining > 0f);
        fill.fillAmount = Mathf.Clamp01(remaining / duration);
    }

    GameObject Group(string name,Transform parent)
    {
        var g=new GameObject(name,typeof(RectTransform));var r=g.GetComponent<RectTransform>();r.SetParent(parent,false);
        r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=Vector2.zero;r.sizeDelta=new Vector2(1600,900);return g;
    }
    RectTransform Rect(string name,Transform parent,Rect rectangle)
    {
        var g=new GameObject(name,typeof(RectTransform));var r=g.GetComponent<RectTransform>();r.SetParent(parent,false);
        r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(rectangle.x,-rectangle.y);
        r.sizeDelta=new Vector2(rectangle.width,rectangle.height);return r;
    }
    Image Picture(string name,Transform parent,Rect rect,Sprite sprite,Color color,bool block=false)
    {
        var r=Rect(name,parent,rect);var i=r.gameObject.AddComponent<Image>();i.sprite=sprite!=null?sprite:game.whiteSprite;i.color=color;i.raycastTarget=block;
        if(sprite!=null)i.type=Image.Type.Sliced;return i;
    }
    Text Label(string name,Transform parent,Rect rect,string text,int size,bool bold=false)
    {
        var r=Rect(name,parent,rect);var t=r.gameObject.AddComponent<Text>();t.font=bold?game.titleFont:game.bodyFont;t.fontSize=size;
        t.color=new Color(.95f,.92f,.84f);t.alignment=TextAnchor.MiddleCenter;t.text=text;t.raycastTarget=false;
        t.horizontalOverflow=HorizontalWrapMode.Overflow;t.verticalOverflow=VerticalWrapMode.Overflow;t.supportRichText=false;return t;
    }
    Button Button(string name,Transform parent,Rect rect,string caption,UnityEngine.Events.UnityAction action,out Text text)
    {
        var image=Picture(name,parent,rect,buttonSprite,new Color(.21f,.25f,.20f),true);var button=image.gameObject.AddComponent<Button>();
        var colors=button.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(1.3f,1.25f,1.08f);
        colors.pressedColor=new Color(.7f,.78f,.68f);colors.selectedColor=new Color(1.15f,1.18f,1.05f);colors.fadeDuration=.12f;button.colors=colors;
        text=Label("Label",image.transform,new Rect(0,0,rect.width,rect.height),caption,28,true);button.onClick.AddListener(action);return button;
    }
    Sprite Rounded(Color fill,Color border)
    {
        const int w=96,h=64;const float radius=12;
        var t=new Texture2D(w,h,TextureFormat.RGBA32,false);t.wrapMode=TextureWrapMode.Clamp;
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)
        {
            Vector2 q=new Vector2(Mathf.Abs(x-w*.5f+.5f)-(w*.5f-radius),Mathf.Abs(y-h*.5f+.5f)-(h*.5f-radius));
            float d=new Vector2(Mathf.Max(q.x,0),Mathf.Max(q.y,0)).magnitude+Mathf.Min(Mathf.Max(q.x,q.y),0)-radius;
            Color c=d>-1.5f?border:fill;c.a*=Mathf.Clamp01(.5f-d);t.SetPixel(x,y,c);
        }
        t.Apply();return Sprite.Create(t,new Rect(0,0,w,h),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(16,16,16,16));
    }
}
