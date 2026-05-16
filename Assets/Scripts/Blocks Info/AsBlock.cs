using UnityEngine;

public class AsBlock : MonoBehaviour
{
    public BlocksInfoScript InfoBlock;
    public bool IsDropped = false;
    private void Update()
    {
        if (IsDropped && Vector3.Distance(FindFirstObjectByType<PlayerMove>().transform.position,transform.position) < 1.5f)
        {
            FindFirstObjectByType<InventorySystem>().ObtainItem(InfoBlock);
            Destroy(gameObject);
        }
    }
}
