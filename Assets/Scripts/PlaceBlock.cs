using UnityEngine;

public class PlaceBlock : MonoBehaviour
{
    float PlacingBlocktimer = 0;
    private void Update()
    {
        if (Input.GetKey(KeyCode.Mouse1))
            PlacingBlocktimer += Time.deltaTime;
        else
            PlacingBlocktimer = Mathf.Infinity;
    }
    public void Place(RaycastHit Hit,HotBar HoldingHotBar)
    {
        if (Hit.transform.TryGetComponent<AsBlock>(out AsBlock AsBlock))
        {
            if (HoldingHotBar.InfoBlock && PlacingBlocktimer > 0.25f)
            {
                bool CanPlaceBlock = true;
                RaycastHit[] Hits = Physics.BoxCastAll(Hit.normal + Hit.transform.position, (Vector3.one / 2f) - new Vector3(0.01f, 0.01f, 0.01f), Vector3.down, Quaternion.identity, 0f);
                for (int i = 0; i < Hits.Length; i++)
                {
                    CanPlaceBlock = false;
                }
                if (!CanPlaceBlock) return;

                PlacingBlocktimer = 0;
                GameObject Block = Instantiate(HoldingHotBar.InfoBlock.BlockPrefab);
                Block.transform.position = Hit.normal + Hit.transform.position;
                HoldingHotBar.Stack -= 1;
                HoldingHotBar.GetComponent<HotBar>().DisplayItem();
                if (HoldingHotBar.Stack <= 0)
                {
                    FindFirstObjectByType<BlockHoldingDisplay>().SetBlock(null);
                    HoldingHotBar.GetComponent<HotBar>().DisplayItem();
                    HoldingHotBar.InfoBlock = null;
                }
            }
        }
    }
}
