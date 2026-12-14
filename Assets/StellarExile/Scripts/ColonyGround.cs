using System.Collections.Generic;
using UnityEngine;

// Земля колонии: остров из обшивки ковчега, площадки, светящиеся дороги к зданиям и декор
// (кристаллы, камни с инеем, ящики, обломки, бочки). Всё неподвижное, поэтому в конце
// склеивается в несколько draw call'ов. Все цвета и числа собраны в начале класса
public static class ColonyGround
{
    // --- Настройки ---
    const int DecorCount = 38;           // сколько декораций пытаемся расставить
    const float DecorMinRadius = 3.4f;   // ближе к центру декор не ставим
    const float KeepFromBuilding = 2.5f; // отступ декора от зданий
    const float KeepFromRoad = 1.0f;     // отступ декора от дорог
    const float KeepFromDecor = 1.2f;    // отступ декора друг от друга

    static readonly Color FrostColor = new Color(0.91f, 0.945f, 0.98f);

    // sites[0] — реактор в центре, дальше здания. mapRadius — радиус острова
    public static void Build(Transform parent, Vector3[] sites, float mapRadius)
    {
        var root = new GameObject("Ground").transform;
        root.SetParent(parent, false);

        var baseMat = Fx.Solid(Fx.Hex(0x2C3F5E));
        var patchA = Fx.Solid(Fx.Hex(0x34496B));
        var patchB = Fx.Solid(Fx.Hex(0x263754));
        var rockMat = Fx.Solid(Fx.Hex(0x1B2538));
        var rockDark = Fx.Solid(Fx.Hex(0x131B2A));
        var plazaMat = Fx.Solid(Fx.Hex(0x4A6490));
        var roadMat = Fx.Solid(Fx.Hex(0x3C547C));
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
            Disc(root, i % 2 == 0 ? patchA : patchB, Mathf.Cos(a) * r, Mathf.Sin(a) * r, Rand(rnd, 2.6f, 5f), 0.03f, 0.03f);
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
            road.localPosition = dir * (len * 0.5f) + new Vector3(0f, 0.0225f, 0f);
            road.localScale = new Vector3(0.8f, 0.045f, len);
            road.localRotation = rot;

            var neon = Fx.Prim(PrimitiveType.Cube, root, neonMat, "RoadLine");
            neon.localPosition = dir * (len * 0.5f) + new Vector3(0f, 0.047f, 0f);
            neon.localScale = new Vector3(0.07f, 0.01f, len * 0.9f);
            neon.localRotation = rot;

            segments.Add(new[] { Vector3.zero, d });
        }

        // Площадки: большая в центре под реактором и по одной под каждым зданием
        Disc(root, plazaMat, 0f, 0f, 4.4f, 0.06f, 0.03f);
        for (int i = 1; i < sites.Length; i++)
            Disc(root, plazaMat, sites[i].x, sites[i].z, 2.9f, 0.06f, 0.03f);

        var ring = Fx.Ring(root, new Color(0f, 0.85f, 1f, 0.3f), 1.9f, 0.05f, "PlazaRing");
        ring.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        ring.transform.localPosition = new Vector3(0f, 0.075f, 0f);

        // Декор: ищем свободные места, не задевая здания, дороги и друг друга
        var placed = new List<Vector3>();
        var crystalMats = new[]
        {
            Fx.Solid(Fx.Hex(0x2FD6EA)),
            Fx.Solid(Fx.Hex(0x1FA5C8)),
            Fx.Solid(Fx.Hex(0x8A6CFF)),
        };
        var rockMats = new[] { Fx.Solid(Fx.Hex(0x5F7396)), Fx.Solid(Fx.Hex(0x4D607F)) };
        var frost = Fx.Solid(FrostColor);
        var crateMats = new[] { Fx.Solid(Fx.Hex(0xC9784C)), Fx.Solid(Fx.Hex(0x7F9E5F)) };
        var hullMat = Fx.Solid(Fx.Hex(0x7D90AD));
        var warnMat = Fx.Solid(Fx.Hex(0xFFB02E));
        var barrelMat = Fx.Solid(Fx.Hex(0xE8742B));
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
            int kind = rnd.Next(100);
            if (kind < 38) Crystals(root, rnd, p, crystalMats, blobMat, glowMat, placedCount % 2 == 0);
            else if (kind < 66) Rock(root, rnd, p, rockMats, frost, blobMat);
            else if (kind < 80) Crates(root, rnd, p, crateMats, warnMat, blobMat);
            else if (kind < 92) HullChunk(root, rnd, p, hullMat, warnMat, blobMat);
            else Barrels(root, rnd, p, barrelMat, blobMat);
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

    // Кристаллы: несколько граней-столбиков с алмазной верхушкой. Через один светятся
    static void Crystals(Transform root, System.Random rnd, Vector3 p, Material[] mats, Material blob, Material glow, bool glows)
    {
        Blob(root, blob, p + new Vector3(0.1f, 0f, -0.25f), 1.9f, 1.5f);
        int n = 3 + rnd.Next(3);
        for (int i = 0; i < n; i++)
        {
            float h = Rand(rnd, 0.7f, 1.8f);
            float w = Rand(rnd, 0.22f, 0.4f);
            var pos = p + new Vector3(Rand(rnd, -0.45f, 0.45f), 0f, Rand(rnd, -0.45f, 0.45f));
            var m = mats[rnd.Next(mats.Length)];
            float yaw = Rand(rnd, 0f, 90f);

            var spire = Fx.Prim(PrimitiveType.Cube, root, m, "Crystal");
            spire.localPosition = pos + new Vector3(0f, h * 0.5f, 0f);
            spire.localScale = new Vector3(w, h, w);
            spire.localRotation = Quaternion.Euler(0f, yaw, 0f);

            var tip = Fx.Prim(PrimitiveType.Cube, root, m, "CrystalTip");
            tip.localPosition = pos + new Vector3(0f, h, 0f);
            tip.localScale = Vector3.one * (w * 1.15f);
            tip.localRotation = Quaternion.Euler(45f, yaw + 45f, 45f);
        }
        if (glows)
        {
            var g = Fx.Prim(PrimitiveType.Quad, root, glow, "CrystalGlow");
            g.localPosition = p + new Vector3(0f, 0.9f, 0f);
            g.localRotation = Quaternion.Euler(SceneRig.Pitch, SceneRig.Yaw, 0f);
            g.localScale = Vector3.one * 2.6f;
        }
    }

    // Камень: приплюснутая глыба с шапкой инея, как сугроб на валуне
    static void Rock(Transform root, System.Random rnd, Vector3 p, Material[] mats, Material frost, Material blob)
    {
        float w = Rand(rnd, 0.6f, 1.2f), d = Rand(rnd, 0.5f, 1.0f), h = Rand(rnd, 0.35f, 0.75f);
        float yaw = Rand(rnd, 0f, 180f);
        Blob(root, blob, p + new Vector3(0.08f, 0f, -0.2f), w * 2.1f, d * 1.9f);

        var rock = Fx.Prim(PrimitiveType.Cube, root, mats[rnd.Next(mats.Length)], "Rock");
        rock.localPosition = p + new Vector3(0f, h * 0.5f, 0f);
        rock.localScale = new Vector3(w, h, d);
        rock.localRotation = Quaternion.Euler(Rand(rnd, -6f, 6f), yaw, Rand(rnd, -6f, 6f));

        var cap = Fx.Prim(PrimitiveType.Cube, root, frost, "Frost");
        cap.localPosition = p + new Vector3(0f, h + 0.025f, 0f);
        cap.localScale = new Vector3(w * 0.86f, 0.07f, d * 0.86f);
        cap.localRotation = Quaternion.Euler(0f, yaw, 0f);
    }

    // Ящики: стопка из двух-трёх, с жёлтой полосой
    static void Crates(Transform root, System.Random rnd, Vector3 p, Material[] mats, Material stripe, Material blob)
    {
        Blob(root, blob, p + new Vector3(0.1f, 0f, -0.25f), 1.7f, 1.4f);
        float yaw = Rand(rnd, 0f, 90f);
        int n = 2 + rnd.Next(2);
        for (int i = 0; i < n; i++)
        {
            float s = Rand(rnd, 0.42f, 0.62f);
            var pos = p + new Vector3(i == 0 ? 0f : Rand(rnd, -0.45f, 0.45f), 0f, i == 0 ? 0f : Rand(rnd, -0.4f, 0.4f));
            var c = Fx.Prim(PrimitiveType.Cube, root, mats[rnd.Next(mats.Length)], "Crate");
            c.localPosition = pos + new Vector3(0f, s * 0.5f, 0f);
            c.localScale = Vector3.one * s;
            c.localRotation = Quaternion.Euler(0f, yaw + i * 23f, 0f);

            var band = Fx.Prim(PrimitiveType.Cube, root, stripe, "Stripe");
            band.localPosition = pos + new Vector3(0f, s * 0.5f, 0f);
            band.localScale = new Vector3(s * 1.02f, s * 0.14f, s * 1.02f);
            band.localRotation = c.localRotation;
        }
    }

    // Обломок обшивки ковчега: наклонённая плита с предупреждающей полосой и стойкой
    static void HullChunk(Transform root, System.Random rnd, Vector3 p, Material hull, Material warn, Material blob)
    {
        Blob(root, blob, p + new Vector3(0.1f, 0f, -0.3f), 2.4f, 1.7f);
        float yaw = Rand(rnd, 0f, 180f);
        Quaternion tilt = Quaternion.Euler(Rand(rnd, -14f, 14f), yaw, Rand(rnd, -10f, 10f));

        var plate = Fx.Prim(PrimitiveType.Cube, root, hull, "HullPlate");
        plate.localPosition = p + new Vector3(0f, 0.38f, 0f);
        plate.localScale = new Vector3(1.6f, 0.14f, 0.95f);
        plate.localRotation = tilt;

        var stripe = Fx.Prim(PrimitiveType.Cube, root, warn, "HullStripe");
        stripe.localPosition = p + new Vector3(0f, 0.38f, 0f);
        stripe.localScale = new Vector3(1.62f, 0.145f, 0.16f);
        stripe.localRotation = tilt;

        var strut = Fx.Prim(PrimitiveType.Cube, root, hull, "HullStrut");
        strut.localPosition = p + new Vector3(0.45f, 0.2f, 0f);
        strut.localScale = new Vector3(0.14f, 0.4f, 0.14f);
        strut.localRotation = Quaternion.Euler(0f, yaw, 0f);
    }

    // Бочки с топливом
    static void Barrels(Transform root, System.Random rnd, Vector3 p, Material barrel, Material blob)
    {
        Blob(root, blob, p + new Vector3(0.1f, 0f, -0.2f), 1.5f, 1.2f);
        int n = 2 + rnd.Next(2);
        for (int i = 0; i < n; i++)
        {
            var pos = p + new Vector3(Rand(rnd, -0.35f, 0.35f), 0f, Rand(rnd, -0.35f, 0.35f));
            var b = Fx.Prim(PrimitiveType.Cylinder, root, barrel, "Barrel");
            b.localPosition = pos + new Vector3(0f, 0.27f, 0f);
            b.localScale = new Vector3(0.36f, 0.27f, 0.36f);
        }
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
        t.localPosition = new Vector3(pos.x, 0.085f, pos.z);
        t.localRotation = Quaternion.Euler(90f, 0f, 0f);
        t.localScale = new Vector3(sx, sz, 1f);
    }

    static float Rand(System.Random rnd, float min, float max) => Mathf.Lerp(min, max, (float)rnd.NextDouble());
}
