using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class HotBar : MonoBehaviour
{
    [Range(0,64)]
    public int Stack;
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
        }

        return false;
    }
    void DropItem()
    {

    }
    public void SwapItem(int Index)
    {
        string itemName = transform.name;
        
        string parsedName = Regex.Replace(itemName, @"\D", "");
         
        if (Index == int.Parse(parsedName))
        {
            GetComponent<Image>().color = Color.red;
        }
        else
        {
            GetComponent<Image>().color = Color.white;
        }
    }
}
