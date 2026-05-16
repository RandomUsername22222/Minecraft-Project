using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public float Hp = 100;
    public Slider HpSlider;
    public void TakeDamage(int damage)
    {
        Hp -= damage;
    }
    private void Update()
    {
        Hp = Mathf.Clamp(Hp, 0, 100);
        if (HpSlider)
        {
            HpSlider.value = (Hp - 0)/(100 - 0);
        }
    }
}
