using DG.Tweening;
using System.Text.RegularExpressions;
using UnityEngine;

public class BlockHoldingDisplay : MonoBehaviour
{
    public BlocksInfoScript Info;
    GameObject ClonedBlock;
    public void SetBlock(BlocksInfoScript BlockInfo)
    {
        if (!BlockInfo)
        {
            if (ClonedBlock)
            {
                ClonedBlock.transform.DOKill();
                Destroy(ClonedBlock);
            }
            return;
        }
        if (ClonedBlock)
        {
            ClonedBlock.transform.DOKill();
            Destroy(ClonedBlock);
        }
        Info = BlockInfo;
        ClonedBlock = Instantiate(Info.BlockPrefab);
        Destroy(ClonedBlock.GetComponent<AsBlock>());
        ClonedBlock.transform.position = Camera.main.transform.position;
        ClonedBlock.GetComponent<Collider>().excludeLayers = 64;
        ClonedBlock.layer = LayerMask.NameToLayer("Ignore Raycast");
        ClonedBlock.transform.localScale /= 2;
    }
    private void Update()
    {
        if (ClonedBlock)
        {
            Vector3 Direct = Camera.main.transform.position + Camera.main.transform.forward / 2 + Camera.main.transform.up / -2f + Camera.main.transform.right / 2;
            ClonedBlock.transform.DOMove(Direct, 0.1f);
            ClonedBlock.transform.DORotateQuaternion(Camera.main.transform.rotation, 0.1f);
        }
    }
}
