using UnityEngine;

public class MiningBlock : MonoBehaviour
{
    float Breakingtimer = 0;
    AsBlock FocusingBreakingBlock;
    private void Update()
    {
        if (!Input.GetKey(KeyCode.Mouse0)) Breakingtimer = 0;
    }
    public void Mining(RaycastHit Hit)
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
                ParticleSystemManger.ParticlePlay(AsBlock.InfoBlock.ParticleTexture, Resources.Load<GameObject>("DestoryBlockParticle"), Hit.transform.position, 0.1f);
                ItemDrop.Drop(AsBlock.InfoBlock, Hit.transform.position, Vector3.up * 2 + Vector3.right * Random.Range(-1f, 1f) + Vector3.forward * Random.Range(-1f, 1f));
                Destroy(Hit.transform.gameObject);
            }
        }
    }
}
