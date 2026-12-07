
using UnityEngine;

public class ParticleAttractor : MonoBehaviour
{
    public Transform player;
    public float attractionSpeed = 8f;
    public float collectionDistance = 0.3f;
    public ScrapMetalManager scrapMetalManager;

    private ParticleSystem ps;
    private ParticleSystem.Particle[] particles;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();

        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = 0f;

        particles = new ParticleSystem.Particle[main.maxParticles];
    }

    void LateUpdate()
    {
        if (player == null || ps == null)
            return;

        int count = ps.GetParticles(particles);

        for (int i = 0; i < count; i++)
        {
            Vector3 direction = player.position - particles[i].position;

            if (direction.sqrMagnitude < collectionDistance * collectionDistance)
            {
                particles[i].remainingLifetime = 0;

                if (scrapMetalManager != null)
                    scrapMetalManager.ScrapMetalCount++;
            }
            else
            {
                particles[i].velocity = direction.normalized * attractionSpeed;
            }
        }

        ps.SetParticles(particles, count);
    }
}
