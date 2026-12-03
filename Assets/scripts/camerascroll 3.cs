using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class camerascroll : MonoBehaviour
{

    //pocitaci promenne
    public float speed;
    float time = 0f;
    float time2 = 0f;
    public float targettime = 0.05f;
    public float changetime;
    private float temp;
    private int arrayindex=-1;
    private float speedmultiplyier = 1f;
    public float staminatime;
    float staminatimer = 0f;

    //unity objekty promenne
    [SerializeField]
    private Renderer bgRenderer;
    public SpriteRenderer targetSpriteRenderer; // Drag the OTHER object here
    public Sprite rightsideSprite;
    public Sprite leftsideSprite;
    public Sprite FrontSprite;
    public Sprite leftsmear;
    public Sprite rightsmear;
    public Sprite rightwalk1;
    public Sprite rightwalk2;
    public Sprite leftwalk1;
    public Sprite leftwalk2;
    private Sprite[] rightwalkarray;
    private Sprite[] leftwalkarray;
    public SpriteRenderer staminabar;
    public Sprite stamina0p;
    public Sprite stamina20p;
    public Sprite stamina40p;
    public Sprite stamina60p;
    public Sprite stamina80p;
    public Sprite stamina100p;
    // border na pravo
    public Transform bordersquare;
    //border na levo
    public Transform bordersquare1;

    //kolize promenne
    public Collider2D hrac;
    public Collider2D box1;
    public Collider2D box2;

    //press e napoveda
    public Transform pressebutton;
    public SpriteRenderer pressebuttonrenderer;
    public Sprite ebuttondeactivated;
    public Sprite ebuttonactivated;

    //promena pro animaci mezi scenama
    public Sprite animationsprite;
    private bool animace = false;
    public Transform playercube;
    private Vector3 targetScale = new Vector3(0.75f, 0.75f, 0.75f);
    private Vector3 targetPosition = new Vector3(0f, 0.15f, 0f);
    private float animacetime = 0f;

    public Sprite fwwalk1;
    public Sprite fwwalk2;
    private Sprite[] animationarray;
    private int animationindex = 0;
    private float animFrameTimer = 0f;
    private const float animFrameInterval = 0.2f;

//poprve co se pouzijou promenne
private void Awake()
{
    pressebuttonrenderer.sprite = ebuttondeactivated;
    //arraye hodnoty
    rightwalkarray = new Sprite[]
    {
        rightsideSprite,
        rightwalk1,
        rightsideSprite,
        rightwalk2
    };
    leftwalkarray = new Sprite[]
    {
        leftsideSprite,
        leftwalk1,
        leftsideSprite,
        leftwalk2
    };
    animationarray = new Sprite[]{
        animationsprite,
        fwwalk1,
        fwwalk2
    };
    temp = targettime + changetime;
}



    // Update is called once per frame
    void Update()
    {
        //animace
        
        if(animace==true){
            targetSpriteRenderer.sprite = animationarray[animationindex];
            animFrameTimer += Time.deltaTime;
    if (animFrameTimer >= animFrameInterval)
    {
            animFrameTimer -= animFrameInterval;
            Debug.Log("ahoj");
            if(animationindex == 2){
                animationindex = 0;
            }
            animationindex++;
        }
        
            playercube.localScale = Vector3.MoveTowards(
            playercube.localScale,
            targetScale,
            speed *15* Time.deltaTime
        );
        playercube.localPosition = Vector3.MoveTowards(
            playercube.localPosition,
            targetPosition,
            speed*10*Time.deltaTime
        );
        animacetime+=Time.deltaTime;
       
        if(animacetime>0.2f){
            pressebutton.position = new Vector3(pressebutton.position.x, 10f, pressebutton.position.z);
        }
        if(animacetime>1.7f){
            SceneManager.LoadScene("insidecabin1");
        }
        }
        //movement
        else{
        //stamina bar textura
        float ratio = staminatimer / staminatime;

        if (ratio < 0.2f) {
            staminabar.sprite = stamina100p;
        } else if (ratio < 0.4f) {
            staminabar.sprite = stamina80p;
        } else if (ratio < 0.6f) {
            staminabar.sprite = stamina60p;
        } else if (ratio < 0.8f) {
            staminabar.sprite = stamina40p;
        } else if (ratio < 1.0f) {
            staminabar.sprite = stamina20p;
        } else {
            staminabar.sprite = stamina0p;
        }

        //pravy border pozice reset
        if(bordersquare.position.x<-62.8f){
                bordersquare.position = new Vector3(17.2f, bordersquare.position.y, bordersquare.position.z);
            }
        else if(bordersquare.position.x>62.8f){
                bordersquare.position = new Vector3(-17.2f, bordersquare.position.y, bordersquare.position.z);
            }

        //levy border pozice reset
        if(bordersquare1.position.x<-60.8f){
                bordersquare1.position = new Vector3(19.2f, bordersquare1.position.y, bordersquare1.position.z);
            }
        else if(bordersquare1.position.x>60.8f){
                bordersquare1.position = new Vector3(-19.2f, bordersquare1.position.y, bordersquare1.position.z);
            }

        //kolize s border boxem
        if(hrac.IsTouching(box1)||hrac.IsTouching(box2)){
            pressebutton.position = new Vector3(pressebutton.position.x, 2f, pressebutton.position.z);
            if(Keyboard.current.eKey.isPressed){
                pressebuttonrenderer.sprite = ebuttonactivated;
                animace=true;
            }
        }
        else{
            pressebutton.position = new Vector3(pressebutton.position.x, 10f, pressebutton.position.z);
        }

        //stamina
        if(Keyboard.current.shiftKey.isPressed){
                staminatimer+=Time.deltaTime;
                if(staminatimer<staminatime){
                speedmultiplyier = 1.5f;
                }
                else{
                    speedmultiplyier = 1f;
                }
            }
            else{
                speedmultiplyier= 1f;
                if(staminatimer>=0){
                staminatimer-=Time.deltaTime;
                }
            }

        //kontrola pripojeni klavesnice
        if (Keyboard.current == null) return;
        //pohyb na pravo
        if(Keyboard.current.dKey.isPressed){
            time2 = 0f;
            bordersquare.position += Vector3.left * speed * speedmultiplyier * Time.deltaTime*80;
            bordersquare1.position += Vector3.left * speed * speedmultiplyier *Time.deltaTime*80;
            bgRenderer.material.mainTextureOffset += new Vector2(speed * speedmultiplyier *Time.deltaTime, 0);
            if(time<targettime){
                targetSpriteRenderer.sprite = rightsmear;
                temp = 0f;
                arrayindex=0;
            }
            else{
                if(time>temp){
                    arrayindex++;
                    if(arrayindex>3){
                        arrayindex= 0;
                    }
                    targetSpriteRenderer.sprite = rightwalkarray[arrayindex];
                    temp+=changetime;
                }
            }
            
            time+=speedmultiplyier * Time.deltaTime;
        
    }
    //pohyb na levo
    else if(Keyboard.current.aKey.isPressed){
        
        time = 0f;
        bordersquare.position -= Vector3.left * speed * speedmultiplyier *Time.deltaTime*80;
        bordersquare1.position -= Vector3.left * speed * speedmultiplyier *Time.deltaTime*80;
        bgRenderer.material.mainTextureOffset -= new Vector2(speed*speedmultiplyier * Time.deltaTime, 0);
        if(time2<targettime){
            targetSpriteRenderer.sprite = leftsmear;
            temp = 0f;
            arrayindex=0;
        }
        else{
        if(time2>temp){
                    arrayindex++;
                    if(arrayindex>3){
                        arrayindex= 0;
                    }
                    targetSpriteRenderer.sprite = leftwalkarray[arrayindex];
                    temp+=changetime;
                }
        }
        time2+=speedmultiplyier*Time.deltaTime;
    }
    //loadnuti menu
    else if(Keyboard.current.escapeKey.isPressed){
        SceneManager.LoadScene("Menu");
    }
    else if(Keyboard.current.iKey.isPressed){
        SceneManager.LoadScene("inventory");
    }
    //reset casu kdyz idle
    else{
        if(animace==false){
        targetSpriteRenderer.sprite = FrontSprite;
        time = 0f;
        time2 = 0f;
        }
    }
    }}
}