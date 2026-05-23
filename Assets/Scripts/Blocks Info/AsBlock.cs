using UnityEngine;

public class AsBlock : MonoBehaviour
{
    public BlocksInfoScript InfoBlock;
    public bool IsDropped = false;
    PlayerMove Player;
    private void Update()
    {
        if (!Player)
        {
            Player = FindFirstObjectByType<PlayerMove>();
        }
            
        if (IsDropped && Vector3.Distance(Player.transform.position,transform.position) < 1.5f)
        {
            FindFirstObjectByType<InventorySystem>().ObtainItem(InfoBlock,gameObject);
        }
    }
}
