using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ReactorCore : MonoBehaviour, IPointerClickHandler
{
    public event Action<Vector2> Tapped;
    public int Level { get; set; } = 1;

    Transform core, glow;
    Material coreMat, glowMat;
    readonly Transform[] rings = new Transform[4];
    readonly Material[] ringMats = new Material[4];
    Color color = Fx.Cyan;
    float punch;

    public void Build(Camera cam)
    {
        gameObject.AddComponent<SphereCollider>().radius = 0.9f; // зона тапа

        coreMat = Fx.Solid(color, false);
        core = Fx.Prim(PrimitiveType.Sphere, transform, coreMat, "Core");

        glowMat = Fx.Glow(color);
        glow = Fx.Prim(PrimitiveType.Quad, transform, glowMat, "Glow");
        glow.rotation = cam.transform.rotation;

        // Белое "горячее" пятно перед ядром
        var hot = Fx.Prim(PrimitiveType.Quad, transform, Fx.Glow(new Color(1f, 1f, 1f, 0.8f)), "Hot");
        hot.rotation = cam.transform.rotation;
        hot.localPosition = -cam.transform.forward * 0.8f;
        hot.localScale = Vector3.one * 0.9f;

        for (int i = 0; i < rings.Length; i++)
        {
            var lr = Fx.Ring(transform, color, 0.75f + i * 0.12f, 0.035f, "Ring" + i);
            rings[i] = lr.transform;
            ringMats[i] = lr.sharedMaterial;
            rings[i].localRotation = Quaternion.Euler(60f * i, 45f * i, 0f);
        }
    }

    void Update()
    {
        Color target = Level < 5 ? Fx.Cyan : Level < 10 ? Fx.Teal : Level < 15 ? Fx.Magenta : Fx.Red;
        color = Color.Lerp(color, target, Time.deltaTime * 3f);

        punch = Mathf.MoveTowards(punch, 0f, Time.deltaTime * 4f);
        float pulse = Mathf.Lerp(0.9f, 1.08f, (Mathf.Sin(Time.time * 2.1f) + 1f) / 2f) + punch * 0.25f;

        core.localScale = Vector3.one * 1.1f * pulse;
        glow.localScale = Vector3.one * 4.2f * pulse;
        coreMat.color = color;
        glowMat.color = new Color(color.r, color.g, color.b, 0.55f);

        // Каждые 5 уровней добавляется кольцо (максимум 4)
        int active = 1 + Mathf.Clamp(Level / 5, 0, 3);
        for (int i = 0; i < rings.Length; i++)
        {
            rings[i].gameObject.SetActive(i < active);
            float speed = (i % 2 == 0 ? 40f : -55f) * (1f + punch * 3f);
            rings[i].Rotate(new Vector3(1f, 0.6f, 0f) * (speed * Time.deltaTime), Space.Self);
            ringMats[i].color = new Color(color.r, color.g, color.b, 0.8f - i * 0.15f);
        }
    }

    public void Punch() => punch = 1f;

    public void OnPointerClick(PointerEventData e)
    {
        Punch();
        Tapped?.Invoke(e.position);
    }
}
