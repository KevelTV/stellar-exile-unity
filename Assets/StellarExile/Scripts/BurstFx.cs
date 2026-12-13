using System.Collections;
using UnityEngine;

public class BurstFx : MonoBehaviour
{
    ParticleSystem ps;
    LineRenderer ring;
    Material ringMat;
    Coroutine wave;

    public void Build(Camera cam)
    {
        ps = gameObject.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 4f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.25f);
        main.startColor = Fx.Amber;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 200;

        var emission = ps.emission;
        emission.enabled = false;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.6f;
        shape.radiusThickness = 0f; // частицы стартуют с поверхности ядра

        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;

        GetComponent<ParticleSystemRenderer>().sharedMaterial = Fx.Glow(Color.white);
        ps.Play();

        ring = Fx.Ring(transform, Color.white, 0.01f, 0.06f, "Shockwave");
        ring.transform.rotation = cam.transform.rotation;
        ring.enabled = false;
        ringMat = ring.sharedMaterial;
    }

    public void Burst(Vector3 pos, int count = 15)
    {
        transform.position = pos;
        ps.Emit(count);
    }

    public void Shockwave(Vector3 pos, Color c)
    {
        transform.position = pos;
        if (wave != null) StopCoroutine(wave);
        wave = StartCoroutine(Wave(c));
    }

    IEnumerator Wave(Color c)
    {
        ring.enabled = true;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.8f)
        {
            float eased = 1f - (1f - t) * (1f - t);
            Fx.SetRadius(ring, eased * 3.2f);
            ringMat.color = new Color(c.r, c.g, c.b, 1f - t);
            yield return null;
        }
        ring.enabled = false;
    }
}
