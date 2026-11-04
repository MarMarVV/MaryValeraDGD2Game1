using UnityEngine;
using UnityEngine.InputSystem;


//Goal of this script: You are able to move with the secondary camera. When you switch you can't move with the first script.
//When you press num 1 and numb 2 they swap cameras. 
    // Start is called once before the first execution of Update after the MonoBehaviour is created


public class CameraSwitchScript : MonoBehaviour
{
    public GameObject POV1;
    public GameObject POV2;
    public int inUse;

    void Start()
    {
    inUse = 0;
    POV1.SetActive(false);
    POV2.SetActive(true);
    }
    // Update is called once per frame
    void Update()
    {
    /*if current Camera == pov 1, then freeze pov 2.
    Allow for mouse movement and pov1 should always follow player camera
    Reset player position and camera pov1 when switching to pov 2. Pov 
    if POV 2 then disable mouse controls, camera 1 and camera 2 move in relation with player, fixed
    if(tag is POV1,or POV2 ){Transform position to = Cube(player tag)}
    */

       if(Keyboard.current.fKey.isPressed){
           POV1.SetActive(true);
           POV2.SetActive(false);
           inUse = 1;
        }
        if(Keyboard.current.gKey.isPressed){
         inUse = 0;
        POV1.SetActive(false);
        POV2.SetActive(true);
        }
        if(inUse == 1){
         Vector2 mouse = Mouse.current.delta.ReadValue();
         transform.Rotate(0, mouse.x,0);
        }
    }
}
