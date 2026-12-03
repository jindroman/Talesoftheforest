using UnityEngine;
using UnityEngine.InputSystem;

public class floor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed;
    private float speedmultiplyier = 1f;
    public float staminatime;
    float staminatimer = 0f;
    private bool animace = false;

    [SerializeField]
    private Renderer[] bgRenderers;
    public Collider2D hrac;
    public Collider2D box1;
    public Collider2D box2;

    // Update is called once per frame
    void Update()
    {
        if(hrac.IsTouching(box1)||hrac.IsTouching(box2)){
            if(Keyboard.current.eKey.isPressed){
                animace=true;
            }
        }
        if(Keyboard.current.shiftKey.isPressed&&animace == false){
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
                if(staminatimer>0){
                staminatimer-=Time.deltaTime;
                }
            }
        if (Keyboard.current == null) return;
        if(Keyboard.current.dKey.isPressed && animace == false){
            
            foreach (Renderer r in bgRenderers){
                if (r != null) r.material.mainTextureOffset += new Vector2(speed* speedmultiplyier * Time.deltaTime, 0);
            }
    }
    else if(Keyboard.current.aKey.isPressed && animace == false){
        foreach (Renderer r in bgRenderers){
                if (r != null) r.material.mainTextureOffset -= new Vector2(speed*speedmultiplyier * Time.deltaTime, 0);
            }
    }
    }
}
