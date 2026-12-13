using UnityEngine;

[CreateAssetMenu(fileName = "EventScriptableObject", menuName = "Scriptable Objects/EventScriptableObject")]
public class EventScriptableObject : ScriptableObject
{
    public ScriptableObject[] Events;
}
