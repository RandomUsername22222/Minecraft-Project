using UnityEngine;

public static class ParticleSystemManger
{
    public static async void ParticlePlay(Material Material,GameObject ParticlePrefab,Vector3 Pos, float Duration)
    {
        GameObject ParticleClone = Object.Instantiate(ParticlePrefab);
        ParticleClone.GetComponent<ParticleSystemRenderer>().material = Material;
        ParticleClone.transform.position = Pos;
        await Awaitable.WaitForSecondsAsync(Duration);
        ParticleClone.GetComponent<ParticleSystem>().Stop();
        await Awaitable.WaitForSecondsAsync(5);
        Object.Destroy(ParticleClone);
    }
}
