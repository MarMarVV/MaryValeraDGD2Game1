using UnityEngine;
using UnityEngine.InputSystem;
public class MovementScript : MonoBehaviour
{
    public float Speed = 0.15f;
    public float DoubleDash = 0f;

    public Rigidbody RB;
    
    public GameObject YellowWalls;
    public GameObject RedWalls;
    public GameObject BlueWalls;
    public GameObject Textbox;

    public GameManager GameManager;
    public IntroScript IntroScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RB = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
     if(GameManager.TextboxInUse != true){
        transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        //Goal to swap between object behavior. When shift click the travel margin increases to 0.25
        if(Keyboard.current.wKey.isPressed){
            RB.linearVelocity = new Vector3(RB.linearVelocity.x,RB.linearVelocity.y + DoubleDash,RB.linearVelocity.z - Speed);
        }
        if(Keyboard.current.sKey.isPressed){
            RB.linearVelocity = new Vector3(RB.linearVelocity.x,RB.linearVelocity.y + DoubleDash,RB.linearVelocity.z + Speed);
        }
        if(Keyboard.current.aKey.isPressed){
            RB.linearVelocity = new Vector3(RB.linearVelocity.x + Speed,RB.linearVelocity.y + DoubleDash,RB.linearVelocity.z);
        }
        if(Keyboard.current.dKey.isPressed){
            RB.linearVelocity = new Vector3(RB.linearVelocity.x - Speed,RB.linearVelocity.y + DoubleDash,RB.linearVelocity.z);
        }
        //Restrict to key press 2-3 times.
        if(Keyboard.current.spaceKey.isPressed){
            RB.linearVelocity = new Vector3(RB.linearVelocity.x,RB.linearVelocity.y + Speed,RB.linearVelocity.z);
        }

        if(transform.position.y > 2){
            DoubleDash = 0.15f;
        }
     }

    }
    void OnCollisionEnter(Collision collision){
        if(collision.gameObject.CompareTag("Barrier")){
            Debug.Log("barrier");
            RB.linearVelocity = new Vector3(0f, 0f, 0f);
        }

        if(collision.gameObject.CompareTag("Pancake")){
            RB.linearVelocity = new Vector3(0f, 0f, 0f);
            //Play text
            IntroScript.HitFood1 = true;
            Textbox.SetActive(true);
            //Walls go down
            YellowWalls.SetActive(false);
        }

        if(collision.gameObject.CompareTag("Steak")){
            RB.linearVelocity = new Vector3(0f, 0f, 0f);
            //Play text
            IntroScript.HitFood2 = true;
            Textbox.SetActive(true);
            //Walls go down
            BlueWalls.SetActive(false);
        }

        if(collision.gameObject.CompareTag("Meatballs")){
            RB.linearVelocity = new Vector3(0f, 0f, 0f);
            //Play text
            IntroScript.HitFood3 = true;
            Textbox.SetActive(true);
            //Walls go down
            RedWalls.SetActive(false);
        }
    }
}
