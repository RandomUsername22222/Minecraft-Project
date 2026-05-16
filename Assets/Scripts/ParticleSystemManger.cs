using System.Threading.Tasks;
using UnityEngine;

public static class ParticleSystemManger
{
    public static async void ParticlePlay(GameObject ParticlePrefab,Vector3 Pos, float Duration)
    {
        GameObject ParticleClone = Object.Instantiate(ParticlePrefab);
        ParticleClone.transform.position = Pos;
        await Awaitable.WaitForSecondsAsync(Duration);
        ParticleClone.GetComponent<ParticleSystem>().Stop();
        await Awaitable.WaitForSecondsAsync(5);
        Object.Destroy(ParticleClone);
    }
}
