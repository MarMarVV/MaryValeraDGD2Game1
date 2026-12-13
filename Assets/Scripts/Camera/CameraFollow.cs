using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public GameObject MainCam;
    public GameObject SecondCam;
    public GameObject Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        SecondCam.transform.position = Player.transform.position + new Vector3(5f,5.75f ,10.5f);
        MainCam.transform.position = Player.transform.position + new Vector3(0f,3f ,0f);
    }
}
