using System.Collections.Generic;
using UnityEngine;

// Земля колонии: остров из обшивки ковчега, площадки, светящиеся дороги к зданиям и декор
// (кристаллы, камни с инеем, ящики, обломки, бочки). Всё неподвижное, поэтому в конце
// склеивается в несколько draw call'ов. Все цвета и числа собраны в начале класса
public static class ColonyGround
{
    // --- Настройки ---
    const int DecorCount = 38;           // сколько декораций пытаемся расставить
    const float DecorMinRadius = 3.6f;   // ближе к центру декор не ставим
    const float KeepFromBuilding = 2.9f; // отступ декора от зданий
    const float KeepFromRoad = 1.0f;     // отступ декора от дорог
    const float KeepFromDecor = 1.2f;    // отступ декора друг от друга

    // sites[0] — реактор в центре, дальше здания. mapRadius — радиус острова
    public static void Build(Transform parent, Vector3[] sites, float mapRadius)
    {
        var root = new GameObject("Ground").transform;
        root.SetParent(parent, false);

        var baseMat = Fx.Solid(Fx.Hex(0x4D6B99));
        var patchA = Fx.Solid(Fx.Hex(0x597AAB));
        var patchB = Fx.Solid(Fx.Hex(0x425E8A));
        var rockMat = Fx.Solid(Fx.Hex(0x1B2538));
        var rockDark = Fx.Solid(Fx.Hex(0x131B2A));
        var plazaMat = Fx.Solid(Fx.Hex(0x7494C7));
        var roadMat = Fx.Solid(Fx.Hex(0x5E80B3));
        var neonMat = Fx.Solid(Fx.Hex(0x23B7CC), false);
        var blobMat = Fx.Blob(0.4f);

        // Остров: плита, а под ней ступенчатая скала, чтобы он казался парящим куском обломка
        Disc(root, baseMat, 0f, 0f, mapRadius * 2f, 0f, 0.35f);
        Disc(root, rockMat, 0f, 0f, mapRadius * 1.86f, -0.35f, 0.9f);
        Disc(root, rockDark, 0f, 0f, mapRadius * 1.25f, -1.25f, 1.3f);

        var edge = Fx.Ring(root, new Color(0f, 0.85f, 1f, 0.55f), mapRadius - 0.1f, 0.07f, "Edge");
        edge.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        edge.transform.localPosition = new Vector3(0f, 0.04f, 0f);

        var rnd = new System.Random(11);   // фиксированное зерно: карта одинаковая при каждом запуске

        // Пятна другого тона на плите: убирают ощущение одной ровной заливки
        for (int i = 0; i < 9; i++)
        {
            float a = Rand(rnd, 0f, Mathf.PI * 2f);
            float r = Mathf.Sqrt((float)rnd.NextDouble()) * (mapRadius - 2f);
            Disc(root, i % 2 == 0 ? patchA : patchB, Mathf.Cos(a) * r, Mathf.Sin(a) * r, Rand(rnd, 2.6f, 5f), 0.04f, 0.03f);
        }

        // Дороги от реактора к каждому зданию: полотно и неоновая полоса по центру
        var segments = new List<Vector3[]>();
        for (int i = 1; i < sites.Length; i++)
        {
            Vector3 d = sites[i];
            d.y = 0f;
            float len = d.magnitude;
            if (len < 0.1f) continue;
            Vector3 dir = d / len;
            Quaternion rot = Quaternion.LookRotation(dir);

            var road = Fx.Prim(PrimitiveType.Cube, root, roadMat, "Road");
            road.localPosition = dir * (len * 0.5f) + new Vector3(0f, 0.035f, 0f);
            road.localScale = new Vector3(0.9f, 0.07f, len);
            road.localRotation = rot;

            var neon = Fx.Prim(PrimitiveType.Cube, root, neonMat, "RoadLine");
            neon.localPosition = dir * (len * 0.5f) + new Vector3(0f, 0.08f, 0f);
            neon.localScale = new Vector3(0.08f, 0.02f, len * 0.9f);
            neon.localRotation = rot;

            segments.Add(new[] { Vector3.zero, d });
        }

        // Площадки: большая в центре под реактором и по одной под каждым зданием
        Disc(root, plazaMat, 0f, 0f, 4.8f, 0.1f, 0.03f);
        for (int i = 1; i < sites.Length; i++)
            Disc(root, plazaMat, sites[i].x, sites[i].z, 3.6f, 0.1f, 0.03f);

        var ring = Fx.Ring(root, new Color(0f, 0.85f, 1f, 0.3f), 2.2f, 0.05f, "PlazaRing");
        ring.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        ring.transform.localPosition = new Vector3(0f, 0.115f, 0f);

        // Декор: ищем свободные места, не задевая здания, дороги и друг друга.
        // Все модели декора делят один материал, поэтому после склейки это пара draw call'ов
        var placed = new List<Vector3>();
        var decorMat = ModelLib.NewMaterial(0.6f);
        var glowMat = Fx.Glow(new Color(0.2f, 0.9f, 1f, 0.28f));

        int placedCount = 0;
        for (int attempt = 0; attempt < 400 && placedCount < DecorCount; attempt++)
        {
            float a = Rand(rnd, 0f, Mathf.PI * 2f);
            float r = DecorMinRadius + Mathf.Sqrt((float)rnd.NextDouble()) * (mapRadius - 0.9f - DecorMinRadius);
            var p = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            if (!IsFree(p, sites, segments, placed)) continue;

            placed.Add(p);
            placedCount++;
            float yaw = Rand(rnd, 0f, 360f);
            int kind = rnd.Next(100);
            if (kind < 38)
            {
                Place(root, "crystal_" + (char)('a' + rnd.Next(3)), p, yaw, Rand(rnd, 0.9f, 1.3f), decorMat);
                Blob(root, blobMat, p + new Vector3(0.12f, 0f, -0.3f), 2.2f, 1.8f);
                if (placedCount % 2 == 0) CrystalGlow(root, glowMat, p);
            }
            else if (kind < 66)
            {
                Place(root, rnd.Next(2) == 0 ? "rock_a" : "rock_b", p, yaw, Rand(rnd, 1.0f, 1.5f), decorMat);
                Blob(root, blobMat, p + new Vector3(0.1f, 0f, -0.25f), 2.2f, 1.8f);
            }
            else if (kind < 80)
            {
                Place(root, "crates", p, yaw, 1f, decorMat);
                Blob(root, blobMat, p + new Vector3(0.1f, 0f, -0.25f), 1.9f, 1.5f);
            }
            else if (kind < 92)
            {
                Place(root, "hull_chunk", p, yaw, 1f, decorMat);
                Blob(root, blobMat, p + new Vector3(0.1f, 0f, -0.3f), 2.4f, 1.7f);
            }
            else
            {
                Place(root, "barrels", p, yaw, 1f, decorMat);
                Blob(root, blobMat, p + new Vector3(0.1f, 0f, -0.2f), 1.5f, 1.2f);
            }
        }

        // Склеиваем неподвижное: сотни объектов превращаются в несколько отрисовок
        StaticBatchingUtility.Combine(root.gameObject);
    }

    // ---------------------------------------------------------------- проверка места

    static bool IsFree(Vector3 p, Vector3[] sites, List<Vector3[]> roads, List<Vector3> placed)
    {
        for (int i = 0; i < sites.Length; i++)
            if ((p - sites[i]).sqrMagnitude < KeepFromBuilding * KeepFromBuilding) return false;
        for (int i = 0; i < roads.Count; i++)
            if (DistToSegment(p, roads[i][0], roads[i][1]) < KeepFromRoad) return false;
        for (int i = 0; i < placed.Count; i++)
            if ((p - placed[i]).sqrMagnitude < KeepFromDecor * KeepFromDecor) return false;
        return true;
    }

    static float DistToSegment(Vector3 p, Vector3 a, Vector3 b)
    {
        Vector3 ab = b - a;
        float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 0.0001f));
        return (p - (a + ab * t)).magnitude;
    }

    // ---------------------------------------------------------------- декор

    // Ставит модель из библиотеки на землю
    static void Place(Transform root, string model, Vector3 pos, float yaw, float scale, Material mat)
    {
        var mesh = ModelLib.Get(model);
        if (mesh == null) return;
        var go = new GameObject(model);
        go.transform.SetParent(root, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        go.transform.localScale = Vector3.one * scale;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;
    }

    // Голубое свечение над кристаллами
    static void CrystalGlow(Transform root, Material glow, Vector3 p)
    {
        var g = Fx.Prim(PrimitiveType.Quad, root, glow, "CrystalGlow");
        g.localPosition = p + new Vector3(0f, 0.9f, 0f);
        g.localRotation = Quaternion.Euler(SceneRig.Pitch, SceneRig.Yaw, 0f);
        g.localScale = Vector3.one * 3.2f;
    }

    // ---------------------------------------------------------------- примитивы

    // Плоский диск: topY — высота верха, thickness — толщина
    static Transform Disc(Transform parent, Material m, float x, float z, float diameter, float topY, float thickness)
    {
        var t = Fx.Prim(PrimitiveType.Cylinder, parent, m, "Disc");
        t.localScale = new Vector3(diameter, thickness * 0.5f, diameter);
        t.localPosition = new Vector3(x, topY - thickness * 0.5f, z);
        return t;
    }

    // Клякса-тень на земле: плоский квад чуть над площадкой
    static void Blob(Transform parent, Material m, Vector3 pos, float sx, float sz)
    {
        var t = Fx.Prim(PrimitiveType.Quad, parent, m, "Blob");
        t.localPosition = new Vector3(pos.x, 0.12f, pos.z);
        t.localRotation = Quaternion.Euler(90f, 0f, 0f);
        t.localScale = new Vector3(sx, sz, 1f);
    }

    static float Rand(System.Random rnd, float min, float max) => Mathf.Lerp(min, max, (float)rnd.NextDouble());
}
