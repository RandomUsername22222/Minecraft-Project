using UnityEngine;

public class BlockPlace : MonoBehaviour
{
    public float HitRange;
    public GameObject BlockPrefab;
    float BreakingCoolDown = 0;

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
            BreakingCoolDown = 0;
        }
        if (Input.GetKey(KeyCode.Mouse1))
        {
            Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit Hit, HitRange);
            if (Hit.point != Vector3.zero)
            {
                Interaction(Hit);
            }
        }
    }
    void Interaction(RaycastHit Hit)
    {
        if (Hit.transform.TryGetComponent<AsBlock>(out AsBlock AsBlock))
        {
            //Instantiate(HotBarUI.Block).transform.position = Hit.normal + Hit.transform.position;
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
                BreakingCoolDown = 0;
            }
            BreakingCoolDown += Time.deltaTime;
            if (BreakingCoolDown < AsBlock.InfoBlock.Soildness) return;
            if (AsBlock.IsDropped == false)
            {
                GameObject DroppedItem = Instantiate(AsBlock.InfoBlock.BlockPrefab);
                DroppedItem.transform.position = Hit.transform.position;
                DroppedItem.transform.localScale /= 5f;
                ParticleSystemManger.ParticlePlay(AsBlock.InfoBlock.Particle, Hit.transform.position,0.1f);
                DroppedItem.GetComponent<AsBlock>().IsDropped = true;
                DroppedItem.AddComponent<Rigidbody>().AddForce(Vector3.up * 2 + Vector3.right * Random.Range(-1f,1f) + Vector3.forward * Random.Range(-1f, 1f), ForceMode.Impulse);
                Destroy(Hit.transform.gameObject);
            }
        }
    }
}
