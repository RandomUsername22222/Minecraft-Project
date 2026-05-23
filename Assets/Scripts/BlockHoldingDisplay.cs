using DG.Tweening;
using System.Text.RegularExpressions;
using UnityEngine;

public class BlockHoldingDisplay : MonoBehaviour
{
    public BlocksInfoScript Info;
    GameObject ClonedBlock;
    GameObject PlayerHand;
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
            if (PlayerHand)
            {
                PlayerHand.transform.DOKill();
                Destroy(PlayerHand);
            }
            Vector3 Direct = Camera.main.transform.position + Camera.main.transform.forward / 2 + Camera.main.transform.up / -2f + Camera.main.transform.right / 2;
            ClonedBlock.transform.DOMove(Direct, 0.1f);
            ClonedBlock.transform.DORotateQuaternion(Camera.main.transform.rotation, 0.1f);
        }
        if (!ClonedBlock)
        {
            if (!PlayerHand)
            {
                PlayerHand = Instantiate(Resources.Load<GameObject>("Player Hand"));
                PlayerHand.transform.position = Camera.main.transform.position;
            }
            Vector3 Direct = Camera.main.transform.position + Camera.main.transform.forward / 1.5f + Camera.main.transform.up / -3f + Camera.main.transform.right / 2.25f;
            Vector3 EulerRotation = new Vector3(10, 0,10);
            PlayerHand.transform.DOMove(Direct, 0.1f);
            PlayerHand.transform.DORotateQuaternion(Camera.main.transform.rotation * Quaternion.Euler(EulerRotation), 0.1f);
        }
    }
}
