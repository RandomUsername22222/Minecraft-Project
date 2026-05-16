using System.Threading.Tasks;
using UnityEngine;

public static class ItemDrop
{
    public static async void Drop(BlocksInfoScript Info,Vector3 Pos,Vector3 Direct)
    {
        GameObject DroppedItem = Object.Instantiate(Info.BlockPrefab);
        DroppedItem.transform.position = Pos;
        DroppedItem.transform.localScale /= 5f;
        ParticleSystemManger.ParticlePlay(Info.BlockPrefab.GetComponent<Renderer>().sharedMaterial, Resources.Load<GameObject>("DestoryBlockParticle"), Pos, 0.1f);
        DroppedItem.AddComponent<Rigidbody>().AddForce(Direct, ForceMode.Impulse);
        DroppedItem.GetComponent<AsBlock>().enabled = false;
        await Awaitable.WaitForSecondsAsync(1f);
        DroppedItem.GetComponent<AsBlock>().enabled = true;
        DroppedItem.GetComponent<AsBlock>().IsDropped = true;
    }
}
