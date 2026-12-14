using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class IntroScript : MonoBehaviour
{//Using Code from Game0  

    public int Index = 0;
    public string[] IntroArray;
    public string[] SecondaryArray;
    public string[] ThirdArray;

    public string[] Famished;
    public string[] Starving;

    public GameObject Textbox;
    public TMP_Text TextboxText;

    public bool inUse = true;

    public bool OnStart = true;

    public bool HitFood1 = false;

    public bool HitFood2 = false;

    public bool HitFood3 = false;

    public GameObject FinalEnemy;

   // public TMP_Text Text;
    void Start()
    {
        IntroArray[0] = "You feel a cool breeze climb up your back.";
        IntroArray[1] = "Since you fell down here you've gotten an eerie feeling.";
        IntroArray[2] = "No doubt due to the local folktale spun by the locals.";
        IntroArray[3] = "Despite knowing it's all hogwash, you can't shake the feeling.";

        SecondaryArray[0] = "...You take a couple of steps...";
        SecondaryArray[1] = "What is that smell?";
        SecondaryArray[2] = "...";
        SecondaryArray[3] = "Its salty, warm, as if emminating from moist cavern.";
        SecondaryArray[4] = "It's hungry.";

        ThirdArray[0] = "This hallway is so long..";
        ThirdArray[1] = "it doesn't seem to end...";
        ThirdArray[2] = "...";
        ThirdArray[3] = "You're hungry";

        Famished[0] = "...";
        Famished[1] = "You're Famished";

        Starving[0] = "...";
        Starving[1] = "You're STARVING";

        TextboxText.text = IntroArray[Index];
        //
    }

    // Update is called once per frame
    void Update()
    {
        if(OnStart == true){
            TextboxText.text = IntroArray[Index];
        }
        if(HitFood1 == true){
            inUse = true;
            TextboxText.text = SecondaryArray[Index];
        }
        if(HitFood2 == true){
            inUse = true;
            TextboxText.text = ThirdArray[Index];
        }
       if(HitFood3 == true){
            inUse = true;
            TextboxText.text = Starving[Index];
        }
        Debug.Log(TextboxText.text);
        if(Mouse.current.leftButton.wasPressedThisFrame){
             Index += 1;
             NextText();
           // CharArrayFunction();
        }
        
    }
    void NextText(){ 
        if(OnStart == true){
            if(Index > IntroArray.Length - 1){
                inUse = false;
                OnStart = false;
                Index = 0;
                Textbox.SetActive(false);
                //then go to next array.
            }
        }

        if(HitFood1 == true){
            if(Index > SecondaryArray.Length - 1){
                inUse = false;
                HitFood1 = false;
                Index = 0;
                Textbox.SetActive(false);
                 //then go to next array.
            }
        }
        if(HitFood2 == true){
            if(Index > ThirdArray.Length - 1){
                inUse = false;
                HitFood2 = false;
                Index = 0;
                Textbox.SetActive(false);
                 //then go to next array.
            }     
        }
        if(HitFood3 == true){
            if(Index >  Starving.Length - 1){
                inUse = false;
                HitFood3 = false;
                Index = 0;
                Textbox.SetActive(false);
                FinalEnemy.SetActive(true);
                 //then go to next array.
            }
        }
      //IntroArray[Index];
      }

}
