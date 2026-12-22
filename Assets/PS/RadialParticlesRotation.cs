
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(ParticleSystem))]
public class RadialParticlesRotation : MonoBehaviour
{
    [Tooltip("Угол коррекции, если стрелка изначально направлена не вверх")]
    public float angleOffset = 0f;

    [Tooltip("Использовать 3D-поворот частиц (для Mesh)")]
    public bool use3DRotation = true;

    private ParticleSystem ps;
    private ParticleSystem.Particle[] particles;

    void OnEnable()
    {
        ps = GetComponent<ParticleSystem>();
    }

    void LateUpdate()
    {
        if (ps == null || !ps.isPlaying)
            return;

        int count = ps.particleCount;

        if (count == 0)
            return;

        if (particles == null || particles.Length < count)
            particles = new ParticleSystem.Particle[count];

        count = ps.GetParticles(particles);

        var shape = ps.shape;
        Vector3 center = shape.position;

        var main = ps.main;

        // Переводим центр Shape в пространство симуляции
        if (main.simulationSpace == ParticleSystemSimulationSpace.World)
        {
            center = transform.TransformPoint(center);
        }
        else if (main.simulationSpace == ParticleSystemSimulationSpace.Custom
                 && main.customSimulationSpace != null)
        {
            center = main.customSimulationSpace.InverseTransformPoint(
                transform.TransformPoint(center));
        }

        for (int i = 0; i < count; i++)
        {
            Vector3 direction = center - particles[i].position;

            float angle = Mathf.Atan2(direction.y, direction.x)
                          * Mathf.Rad2Deg - 90f + angleOffset;

            if (use3DRotation)
            {
                Vector3 rotation = particles[i].rotation3D;
                rotation.z = -angle;
                particles[i].rotation3D = rotation;
            }
            else
            {
                particles[i].rotation = angle;
            }
        }

        ps.SetParticles(particles, count);
    }
}
