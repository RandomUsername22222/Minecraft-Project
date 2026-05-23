using System.Text.RegularExpressions;
using TMPro;
using Unity.VisualScripting;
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
            if (IsHoldingBar)
                FindFirstObjectByType<BlockHoldingDisplay>().SetBlock(InfoBlock);
            DisplayItem();
            return true;
        }
        else if (Stack < 64 && !InfoBlock)
        {
            Stack++;
            InfoBlock = Block;
            if (IsHoldingBar)
                FindFirstObjectByType<BlockHoldingDisplay>().SetBlock(InfoBlock);
            DisplayItem();
            return true;
        }

        return false;
    }
    private void Update()
    {
        if (Input.GetKey(KeyCode.Q)) DropItem();
        else DropCoolDown = 1;
    }
    public void DisplayItem()
    {
        transform.Find("Text").GetComponent<TextMeshProUGUI>().text = Stack.ToString();
        if (Stack == 0)
        {
            transform.GetComponent<Image>().sprite = null;
        }
        else if (Stack > 0)
        {
            transform.GetComponent<Image>().sprite = InfoBlock.ImageItem;
        }
    }
    float DropCoolDown = 0;
    void DropItem()
    {
        DropCoolDown += Time.deltaTime;
        if (DropCoolDown < 0.1f) return;
        if (!InfoBlock) return;
        if (!IsHoldingBar) return;
        DropCoolDown = 0;
        FindFirstObjectByType<BlockHoldingDisplay>().SetBlock(InfoBlock);
        ItemDrop.Drop(InfoBlock,Camera.main.transform.position, Camera.main.transform.forward * 3);
        Stack--;
        DisplayItem();
        if (Stack == 0)
        {
            DisplayItem();
            FindFirstObjectByType<BlockHoldingDisplay>().SetBlock(null);
            InfoBlock = null;
        }

    }
    bool IsHoldingBar = false;
    public void SwapItem(int Index)
    {
        string itemName = transform.name;
        
        string parsedName = Regex.Replace(itemName, @"\D", "");
         
        if (Index == int.Parse(parsedName))
        {
            FindFirstObjectByType<BlockHoldingDisplay>().SetBlock(InfoBlock);
            FindFirstObjectByType<HandManager>().HoldingItem(this);
            IsHoldingBar = true;
        }
        else
        {
            IsHoldingBar = false;
        }
    }
}
