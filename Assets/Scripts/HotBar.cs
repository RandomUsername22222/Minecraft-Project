using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using static Unity.Collections.AllocatorManager;

public class HotBar : MonoBehaviour
{
    [Range(0,64)]
    public int Stack = 0;
    public InventorySystem InventorySystem;
    public BlocksInfoScript InfoBlock;
    private void Start()
    {
        InventorySystem.SwapItem += SwapItem;
    }
    public bool ObtainBlock(BlocksInfoScript Block)
    {
        if (Stack < 64 && InfoBlock == Block)
        {
            Stack++;
            return true;
        }
        else if (Stack < 64 && !InfoBlock)
        {
            Stack++;
            InfoBlock = Block;
            return true;
        }

        return false;
    }
    private void Update()
    {
        if (Input.GetKey(KeyCode.Q)) DropItem();
    }
    void DropItem()
    {
        if (!InfoBlock)
            return;
        ItemDrop.Drop(InfoBlock,Camera.main.transform.position, Camera.main.transform.forward * 3);
        Stack--;
        if (Stack == 0)
            InfoBlock = null;
    }
    public void SwapItem(int Index)
    {
        string itemName = transform.name;
        
        string parsedName = Regex.Replace(itemName, @"\D", "");
         
        if (Index == int.Parse(parsedName))
        {
            GetComponent<Image>().color = Color.red;
            FindFirstObjectByType<BlockPlace>().HoldingItem(this);
        }
        else
        {
            GetComponent<Image>().color = Color.white;
        }
    }
}
