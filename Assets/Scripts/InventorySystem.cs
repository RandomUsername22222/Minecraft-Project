using System;
using System.Threading.Tasks;
using UnityEditor.Rendering;
using UnityEngine;
using static Unity.Collections.AllocatorManager;

public class InventorySystem : MonoBehaviour
{
    public Transform UnderHotBars;
    public Transform BackpackBars;
    public GameObject Backpack;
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
        if (Input.GetKeyDown(KeyCode.E)) OnInventory();
    }
    void OnInventory()
    {
        if (Backpack.activeSelf)
        {
            Backpack.SetActive(false);
        }
        else
        {
            Backpack.SetActive(true);
        }
    }
    public void ObtainItem(BlocksInfoScript Info,GameObject Self)
    {
        for (int i = 0; i < UnderHotBars.childCount; i++)
        {
            if (UnderHotBars.GetChild(i).GetComponent<HotBar>().ObtainBlock(Info))
            {
                Destroy(Self);
                return;
            }
        }
        for (int i = 0; i < BackpackBars.childCount; i++)
        {
            if (BackpackBars.GetChild(i).GetComponent<HotBar>().ObtainBlock(Info))
            {
                Destroy(Self);
                return;

            }
        }
    }
}
