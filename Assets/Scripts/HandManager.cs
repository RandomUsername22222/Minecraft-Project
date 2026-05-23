using UnityEngine;

public class HandManager : MonoBehaviour
{
    public float HitRange;
    public GameObject BlockPrefab;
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
        GetComponent<PlaceBlock>().Place(Hit, HoldingHotBar);
    }

    void AttackDestory(RaycastHit Hit)
    {
        GetComponent<MiningBlock>().Mining(Hit);
    }
}
