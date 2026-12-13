using UnityEngine;
using UnityEngine.SceneManagement;

//In event of collision -> swap the mcs camera from second position to first. a variable becomes true which switches the inputs of the character. Similar but now in increiments rather than fluid motion.
// This fixes the enemy player and swaps animations so it swats at you. Using the timer mechanic from the first project and first battle. This just has more stats + things that happen.
public class EnemyScript : MonoBehaviour
{
    public bool SwitchInput = false;
    public bool SwitchCamera = false; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    /*OnCollision(Collision collison){
    -Swap Camera from POV1 to POV2;
    -Swap input system for player.
    -Swap animation for enemy.
    -Pause NavigationPathMesh.
    -UI enable a UI where the hunger meter and health meter are shown(if theres extra info that needs to be established)
    -go to next scene;
  
    } 
    WHen you win the fight you destory the gameobj.
    */
}
