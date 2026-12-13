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
        transform.position = Player.transform.position + new Vector3(5f,3f ,10.5f);
    }
}
