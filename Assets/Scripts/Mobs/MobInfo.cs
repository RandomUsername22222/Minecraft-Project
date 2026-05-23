using UnityEngine;

[CreateAssetMenu(fileName = "Create Mob Info")]
public class MobInfo : ScriptableObject
{
    public float Speed;
    public float Drag;
    public float DistanceToSeePlayer;
}
