using UnityEngine;

public class SpaceBackdrop : MonoBehaviour
{
    Material nebulaA, nebulaB;
    Transform comet;
    TrailRenderer trail;
    Vector3 cometStart, cometEnd;
    float cometT = 0.6f;

    public void Build(Camera cam)
    {
        transform.SetParent(cam.transform, false);
        transform.localPosition = new Vector3(0f, 0f, 60f);
        float halfH = cam.orthographicSize, halfW = halfH * cam.aspect;

        // Туманности
        nebulaA = Fx.Glow(Fx.Violet);
        var a = Fx.Prim(PrimitiveType.Quad, transform, nebulaA, "NebulaA");
        a.localPosition = new Vector3(halfW * 0.6f, halfH * 0.6f, 1f);
        a.localScale = Vector3.one * halfW * 3.5f;

        nebulaB = Fx.Glow(Fx.DeepTeal);
        var b = Fx.Prim(PrimitiveType.Quad, transform, nebulaB, "NebulaB");
        b.localPosition = new Vector3(-halfW * 0.8f, -halfH * 0.6f, 1f);
        b.localScale = Vector3.one * halfW * 2.8f;

        // Звёзды: один ParticleSystem, частицы расставлены вручную
        var ps = gameObject.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.startLifetime = 100000f;
        main.startSpeed = 0f;
        main.maxParticles = 200;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        var emission = ps.emission;
        emission.enabled = false;
        var shape = ps.shape;
        shape.enabled = false;
        GetComponent<ParticleSystemRenderer>().sharedMaterial = Fx.Glow(Color.white);
        ps.Play();
        for (int i = 0; i < 140; i++)
        {
            var p = new ParticleSystem.EmitParams
            {
                position = new Vector3(Random.Range(-halfW, halfW), Random.Range(-halfH, halfH), 0f),
                velocity = Vector3.zero,
                startSize = Random.Range(0.04f, 0.14f),
                startColor = new Color(1f, 1f, 1f, Random.Range(0.3f, 1f))
            };
            ps.Emit(p, 1);
        }

        // Комета
        cometStart = new Vector3(-halfW * 1.2f, halfH * 0.7f, 0f);
        cometEnd = new Vector3(halfW * 1.2f, halfH * 0.35f, 0f);
        comet = new GameObject("Comet").transform;
        comet.SetParent(transform, false);
        comet.localPosition = cometEnd;
        trail = comet.gameObject.AddComponent<TrailRenderer>();
        trail.time = 0.5f;
        trail.startWidth = 0.07f;
        trail.endWidth = 0f;
        trail.sharedMaterial = Fx.Glow(Color.white, false);
        trail.startColor = Fx.Cyan;
        trail.endColor = new Color(0f, 1f, 1f, 0f);
    }

    void Update()
    {
        float p = 0.3f + 0.12f * Mathf.Sin(Time.time * 0.3f);
        nebulaA.color = new Color(Fx.Violet.r, Fx.Violet.g, Fx.Violet.b, p + 0.2f);
        nebulaB.color = new Color(Fx.DeepTeal.r, Fx.DeepTeal.g, Fx.DeepTeal.b, p);

        // Цикл 12 секунд, сам пролёт занимает первую четверть
        cometT += Time.deltaTime / 12f;
        if (cometT >= 1f)
        {
            cometT = 0f;
            comet.localPosition = cometStart;
            trail.Clear();
        }
        float f = cometT * 4f;
        if (f <= 1f) comet.localPosition = Vector3.Lerp(cometStart, cometEnd, f);
    }
}
