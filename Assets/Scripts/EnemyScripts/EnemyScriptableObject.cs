using UnityEngine;

[CreateAssetMenu(fileName = "EnemyScriptableObject", menuName = "Scriptable Objects/EnemyScriptableObject")]
public class EnemyScriptableObject : ScriptableObject
{
    public string Name;
    public int Dmg;
    public int Spd;
    public GameObject AttackPattern;
    public GameObject Sprite;
    public string Description;

}
