using UnityEngine;
using UnityEngine.AI;

//This Script is the AI for the mobs that follow you. They are trying to eat you, following the hungry motif. You have to avoid them bouncing around space and reversing gravity.
public class TrackingScript : MonoBehaviour
{
    public GameObject Player;
    public NavMeshAgent Enemy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Enemy.SetDestination(Player.transform.position);  
    }
}
