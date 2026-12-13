using System.Collections.Generic;
using UnityEngine;

public class ColonyCity : MonoBehaviour
{
    public int Level { get; set; } = 1;

    class Building
    {
        public Transform body, roof, winA, winB;
        public float bonus, height;
    }

    const float Spacing = 1.7f;
    readonly List<Building> buildings = new List<Building>();
    Material windowMat;
    Transform drone;

    public void Build(Camera cam)
    {
        var wallMat = Fx.Solid(Fx.WallBlue);
        var roofMat = Fx.Solid(Fx.Cyan);
        windowMat = Fx.Solid(Fx.Amber, false);

        var ground = Fx.Prim(PrimitiveType.Cylinder, transform, Fx.Solid(Fx.Hex(0x16202E)), "Platform");
        ground.localScale = new Vector3(6.8f, 0.1f, 6.8f);
        ground.localPosition = new Vector3(0f, -0.1f, 0f);

        var pillar = Fx.Prim(PrimitiveType.Cylinder, transform, Fx.Solid(Fx.Hex(0x263850)), "Pillar");
        pillar.localScale = new Vector3(0.35f, 0.8f, 0.35f);
        pillar.localPosition = new Vector3(0f, 0.8f, 0f);

        var rnd = new System.Random(7);
        for (int x = -1; x <= 1; x++)
            for (int z = -1; z <= 1; z++)
            {
                if (x == 0 && z == 0) continue; // в центре стоит реактор
                var root = new GameObject("Building").transform;
                root.SetParent(transform, false);
                root.localPosition = new Vector3(x * Spacing, 0f, z * Spacing);

                var b = new Building { bonus = (float)rnd.NextDouble() * 0.5f, height = 0.1f };
                b.body = Fx.Prim(PrimitiveType.Cube, root, wallMat, "Body");
                b.roof = Fx.Prim(PrimitiveType.Cube, root, roofMat, "Roof");
                b.roof.localScale = new Vector3(1.04f, 0.06f, 1.04f);
                b.winA = Fx.Prim(PrimitiveType.Cube, root, windowMat, "WindowA");
                b.winA.localScale = new Vector3(0.25f, 0.25f, 0.06f);
                b.winB = Fx.Prim(PrimitiveType.Cube, root, windowMat, "WindowB");
                b.winB.localScale = new Vector3(0.06f, 0.25f, 0.25f);
                buildings.Add(b);
            }

        drone = Fx.Prim(PrimitiveType.Sphere, transform, Fx.Solid(Fx.Red, false), "Drone");
        drone.localScale = Vector3.one * 0.16f;
        var droneGlow = Fx.Prim(PrimitiveType.Quad, drone, Fx.Glow(new Color(Fx.Red.r, Fx.Red.g, Fx.Red.b, 0.6f)), "Glow");
        droneGlow.rotation = cam.transform.rotation;
        droneGlow.localScale = Vector3.one * 5f;
    }

    void Update()
    {
        float pulse = Mathf.Lerp(0.35f, 1f, Mathf.PingPong(Time.time * 0.5f, 1f));
        windowMat.color = Fx.Amber * pulse;

        foreach (var b in buildings)
        {
            // Здания плавно растут вместе с уровнем реактора
            float target = Mathf.Min(0.6f + Level * 0.12f + b.bonus, 2.1f);
            b.height = Mathf.Lerp(b.height, target, Time.deltaTime * 3f);
            float h = b.height;
            b.body.localScale = new Vector3(1f, h, 1f);
            b.body.localPosition = new Vector3(0f, h / 2f, 0f);
            b.roof.localPosition = new Vector3(0f, h, 0f);
            b.winA.localPosition = new Vector3(0f, h * 0.55f, -0.5f);
            b.winB.localPosition = new Vector3(-0.5f, h * 0.55f, 0f);
        }

        float a = Time.time * Mathf.PI * 2f / 10f;
        drone.localPosition = new Vector3(Mathf.Cos(a) * 3f, 2.8f + Mathf.Sin(a * 3f) * 0.2f, Mathf.Sin(a) * 3f);
    }
}
