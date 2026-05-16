using System;
using System.Threading.Tasks;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    public GameObject[] UnderHotBars;
    public GameObject[] BackpackBars;
    public Action<int> SwapItem;
    private async void Start()
    {
        await Awaitable.WaitForSecondsAsync(0.001f);
        SwapItem.Invoke(0);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SwapItem.Invoke(0);
        else if (Input.GetKeyDown(KeyCode.Alpha2))
            SwapItem.Invoke(1);
        else if (Input.GetKeyDown(KeyCode.Alpha3))
            SwapItem.Invoke(2);
        else if (Input.GetKeyDown(KeyCode.Alpha4))
            SwapItem.Invoke(3);
        else if (Input.GetKeyDown(KeyCode.Alpha5))
            SwapItem.Invoke(4);
        else if (Input.GetKeyDown(KeyCode.Alpha6))
            SwapItem.Invoke(5);
        else if (Input.GetKeyDown(KeyCode.Alpha7))
            SwapItem.Invoke(6);
        else if (Input.GetKeyDown(KeyCode.Alpha8))
            SwapItem.Invoke(7);
        else if (Input.GetKeyDown(KeyCode.Alpha9))
            SwapItem.Invoke(8);
        else if (Input.GetKeyDown(KeyCode.Alpha0))
            SwapItem.Invoke(9);
    }
    public void ObtainItem(BlocksInfoScript Info)
    {
        foreach (var item in UnderHotBars)
        {
            if (!item.GetComponent<HotBar>().InfoBlock)
            {
                item.GetComponent<HotBar>().InfoBlock = Info;
                break;
            }

            else if (item.GetComponent<HotBar>().InfoBlock)
                if (item.GetComponent<HotBar>().Stack > 64)
                {
                    item.GetComponent<HotBar>().Stack++;
                    break;
                }
        }
    }
}
