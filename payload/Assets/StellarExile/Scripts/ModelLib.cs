using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Библиотека моделей. Все модели лежат в одном файле Resources/Models/models.bytes, который
// собирает генератор Tools/ModelGen/build.py. Здесь файл разбирается в Mesh, а палитра цветов
// превращается в маленькую текстуру: каждая грань модели красится одной ячейкой палитры.
// Чтобы поправить или добавить модель, меняй Tools/ModelGen/models.py и запускай build.py
public static class ModelLib
{
    // Если модели вывернуты наизнанку (видны внутренности), поставь true: порядок вершин перевернётся
    const bool FlipWinding = false;
    const int PaletteSize = 16;      // палитра лежит в текстуре 16×16, как в palette.py
    const float PosScale = 4096f;    // позиции в файле хранятся в 1/4096 единицы

    static Dictionary<string, Mesh> meshes;
    static Texture2D palette;
    static Shader shader;

    // Меш по имени ("furnace", "rock_a" и т.д.). null, если такой модели нет
    public static Mesh Get(string name)
    {
        EnsureLoaded();
        meshes.TryGetValue(name, out var mesh);
        return mesh;
    }

    // Новый материал под палитру. frost: сколько инея на крышах (0 — совсем нет, у печи мало)
    public static Material NewMaterial(float frost)
    {
        EnsureLoaded();
        if (shader == null) shader = Resources.Load<Shader>("StellarToon");
        if (shader == null || palette == null)
        {
            Debug.LogError("Не найден Resources/StellarToon.shader или палитра моделей");
            return Fx.Solid(Fx.Hex(0x7C96B8));   // запасной вариант: простой серо-голубой, не розовый
        }
        var mat = new Material(shader) { mainTexture = palette };
        mat.SetFloat("_Frost", frost);
        return mat;
    }

    static void EnsureLoaded()
    {
        if (meshes != null) return;
        meshes = new Dictionary<string, Mesh>();

        var asset = Resources.Load<TextAsset>("Models/models");
        if (asset == null)
        {
            Debug.LogError("Не найден Resources/Models/models.bytes: запусти Tools/ModelGen/build.py");
            return;
        }

        try
        {
            using (var ms = new MemoryStream(asset.bytes))
            using (var r = new BinaryReader(ms))
            {
                if (new string(r.ReadChars(4)) != "STM1") throw new IOException("Неверный формат models.bytes");
                ReadPalette(r);
                int count = r.ReadUInt16();
                for (int i = 0; i < count; i++)
                {
                    string name = new string(r.ReadChars(r.ReadByte()));
                    meshes[name] = ReadMesh(r, name);
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Ошибка чтения моделей: " + e.Message);
        }
    }

    static void ReadPalette(BinaryReader r)
    {
        int n = r.ReadByte();
        palette = new Texture2D(PaletteSize, PaletteSize, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,   // цвета ячеек не должны смешиваться
            wrapMode = TextureWrapMode.Clamp
        };
        var px = new Color32[PaletteSize * PaletteSize];
        for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 0, 255, 0);   // пустая ячейка бросается в глаза
        for (int i = 0; i < n; i++) px[i] = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadByte());
        palette.SetPixels32(px);
        palette.Apply(false, false);
    }

    static Mesh ReadMesh(BinaryReader r, string name)
    {
        int vc = r.ReadUInt16();
        int ic = (int)r.ReadUInt32();
        var verts = new Vector3[vc];
        var normals = new Vector3[vc];
        var outline = new Color32[vc];
        var uvs = new Vector2[vc];

        for (int i = 0; i < vc; i++)
            verts[i] = new Vector3(r.ReadInt16() / PosScale, r.ReadInt16() / PosScale, r.ReadInt16() / PosScale);
        for (int i = 0; i < vc; i++)
            normals[i] = new Vector3(r.ReadSByte() / 127f, r.ReadSByte() / 127f, r.ReadSByte() / 127f).normalized;
        // Сглаженная нормаль для контура упакована в цвет вершины: -1..1 -> 0..255
        for (int i = 0; i < vc; i++)
        {
            float x = r.ReadSByte() / 127f, y = r.ReadSByte() / 127f, z = r.ReadSByte() / 127f;
            outline[i] = new Color32(Pack(x), Pack(y), Pack(z), 255);
        }
        for (int i = 0; i < vc; i++)
        {
            int c = r.ReadByte();
            uvs[i] = new Vector2((c % PaletteSize + 0.5f) / PaletteSize, (c / PaletteSize + 0.5f) / PaletteSize);
        }
        var tris = new int[ic];
        for (int i = 0; i < ic; i++) tris[i] = r.ReadUInt16();
        if (FlipWinding)
            for (int i = 0; i < ic; i += 3) { int t = tris[i + 1]; tris[i + 1] = tris[i + 2]; tris[i + 2] = t; }

        var mesh = new Mesh { name = name, vertices = verts, normals = normals, uv = uvs, colors32 = outline, triangles = tris };
        mesh.RecalculateBounds();
        return mesh;
    }

    static byte Pack(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v * 127.5f + 127.5f), 0, 255);
}
