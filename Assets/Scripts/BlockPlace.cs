using UnityEngine;

public class BlockPlace : MonoBehaviour
{
    public float HitRange;
    public GameObject BlockPrefab;
    float Breakingtimer = 0;
    float PlacingBlocktimer = 0;
    public HotBar HoldingHotBar;
    public void HoldingItem(HotBar HotBar)
    {
        HoldingHotBar = HotBar; 
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Mouse0))
        {
            Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward,out RaycastHit Hit, HitRange);
            if (Hit.point != Vector3.zero)
            {
                AttackDestory(Hit);
            }
        }
        else
        {
            Breakingtimer = 0;
        }
        if (Input.GetKey(KeyCode.Mouse1))
        {
            PlacingBlocktimer += Time.deltaTime;
            Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit Hit, HitRange);
            if (Hit.point != Vector3.zero)
            {
                Interaction(Hit);
            }
        }
        else
        {
            PlacingBlocktimer = Mathf.Infinity;
        }
    }
    void Interaction(RaycastHit Hit)
    {
        if (Hit.transform.TryGetComponent<AsBlock>(out AsBlock AsBlock))
        {
            if (HoldingHotBar.InfoBlock && PlacingBlocktimer > 0.25f)
            {
                PlacingBlocktimer = 0;
                Instantiate(HoldingHotBar.InfoBlock.BlockPrefab).transform.position = Hit.normal + Hit.transform.position;
                HoldingHotBar.Stack -= 1;
                HoldingHotBar.GetComponent<HotBar>().DisplayItem();
                if (HoldingHotBar.Stack <= 0)
                {
                    HoldingHotBar.GetComponent<HotBar>().DisplayItem();
                    HoldingHotBar.InfoBlock = null;
                }
            }
        }
    }
    AsBlock FocusingBreakingBlock;
    void AttackDestory(RaycastHit Hit)
    {
        if (Hit.transform.TryGetComponent<AsBlock>(out AsBlock AsBlock)) 
        {
            if (FocusingBreakingBlock != AsBlock)
            {
                FocusingBreakingBlock = AsBlock;
                Breakingtimer = 0;
            }
            Breakingtimer += Time.deltaTime;
            if (Breakingtimer < AsBlock.InfoBlock.BreakingTimer) return;
            if (AsBlock.IsDropped == false)
            {
                Breakingtimer = 0;
                ParticleSystemManger.ParticlePlay(AsBlock.InfoBlock.BlockPrefab.GetComponent<Renderer>().sharedMaterial, Resources.Load<GameObject>("DestoryBlockParticle"), Hit.transform.position, 0.1f);
                ItemDrop.Drop(AsBlock.InfoBlock,Hit.transform.position, Vector3.up * 2 + Vector3.right * Random.Range(-1f, 1f) + Vector3.forward * Random.Range(-1f, 1f));
                Destroy(Hit.transform.gameObject);
            }
        }
    }
}
