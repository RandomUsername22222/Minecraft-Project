using UnityEngine;

public static class OnBlockPlace
{
    public static void BlockPlace(BlocksInfoScript Info,Vector3 Pos)
    {
        GameObject Block = Object.Instantiate(Info.BlockPrefab);
        Block.transform.position = Pos;
    }
}
