using System.Threading.Tasks;
using UnityEngine;

public static class ItemDrop
{
    public static async void Drop(BlocksInfoScript Info,Vector3 Pos,Vector3 Direct)
    {
        GameObject DroppedItem = Object.Instantiate(Info.BlockPrefab);
        DroppedItem.GetComponent<AsBlock>().IsDropped = true;
        DroppedItem.transform.position = Pos;
        DroppedItem.transform.localScale /= 5f;
        DroppedItem.AddComponent<Rigidbody>().AddForce(Direct, ForceMode.Impulse);
        DroppedItem.GetComponent<Collider>().excludeLayers = LayerMask.GetMask("Player", "Item","Ignore Raycast");
        DroppedItem.layer = LayerMask.NameToLayer("Item");
        DroppedItem.GetComponent<AsBlock>().enabled = false;
        await Awaitable.WaitForSecondsAsync(.7f);
        DroppedItem.GetComponent<AsBlock>().enabled = true;
        
    }
}
