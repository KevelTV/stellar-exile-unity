using UnityEngine;

// Короткая голографическая вспышка при завершении постройки.
// Не меняет GameState и не обращается к GameRules.
public class BuildFx : MonoBehaviour
{
    LineRenderer ring;
    ParticleSystem sparks;
    float timer;
    bool playing;

    const float Duration = 1.1f;

    public void Build()
    {
        ring = Fx.Ring(transform, Fx.Cyan, 0.5f, 0.045f, "BuildCompleteRing");
        ring.enabled = false;

        sparks = gameObject.AddComponent<ParticleSystem>();
        var main = sparks.main;
        main.loop = false;
        main.playOnAwake = false;
        main.maxParticles = 64;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 3.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.09f);
        main.startColor = Fx.Cyan;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = sparks.emission;
        emission.enabled = false;

        var shape = sparks.shape;
        shape.enabled = false;

        var renderer = GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = Fx.Glow(Fx.Cyan);
        renderer.maxParticleSize = 0.12f;
    }

    public void PlayAt(Vector3 position)
    {
        if (ring == null || sparks == null) return;

        transform.position = position;
        timer = 0f;
        playing = true;

        ring.enabled = true;
        ring.startColor = new Color(Fx.Cyan.r, Fx.Cyan.g, Fx.Cyan.b, 0.9f);
        ring.endColor = new Color(Fx.Cyan.r, Fx.Cyan.g, Fx.Cyan.b, 0f);
        Fx.SetRadius(ring, 0.5f);

        sparks.Clear();
        var emit = new ParticleSystem.EmitParams();
        for (int i = 0; i < 28; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(1.2f, 3.2f);
            emit.position = position;
            emit.velocity = new Vector3(Mathf.Cos(angle) * speed, Random.Range(0.3f, 1.8f), Mathf.Sin(angle) * speed);
            emit.startColor = Color.Lerp(Fx.Cyan, Color.white, Random.value * 0.45f);
            sparks.Emit(emit, 1);
        }
    }

    void Update()
    {
        if (!playing) return;

        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / Duration);
        float radius = Mathf.Lerp(0.5f, 2.2f, t);
        Fx.SetRadius(ring, radius);
        ring.widthMultiplier = Mathf.Lerp(0.045f, 0f, t);

        if (timer >= Duration)
        {
            playing = false;
            ring.enabled = false;
        }
    }
}
