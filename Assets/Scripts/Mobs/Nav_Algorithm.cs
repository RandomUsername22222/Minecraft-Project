using System.Threading.Tasks;
using UnityEngine;

public class Nav_Algorithm : MonoBehaviour
{
    public Grid_Algorithm Grid;
    public Transform Player;
    private async void Start()
    {
        await Awaitable.WaitForSecondsAsync(1);
        Grid.GeneratePath(transform.position,Player.position);
    }
}
