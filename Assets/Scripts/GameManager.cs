using UnityEngine;

public class GameManager : MonoBehaviour
{
    public MovementScript PlayerMov;
    public IntroScript TextboxUI;

    public bool TextboxInUse = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(TextboxUI.inUse == true){
            TextboxInUse = true;
        } else {
            TextboxInUse = false;
        }
    }
}
