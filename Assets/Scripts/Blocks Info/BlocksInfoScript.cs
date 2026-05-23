using UnityEngine;
[CreateAssetMenu(fileName = "CreateinfoBlock")]
public class BlocksInfoScript : ScriptableObject
{
    public GameObject BlockPrefab;
    public float BreakingTimer;
    public Sprite ImageItem;
    public Material ParticleTexture;
}
