using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Модули колонии. Сначала ищем готовый префаб в Resources/Models,
// если его нет, строим процедурную low-poly заглушку из примитивов.
// Материалы кэшируются по цвету, чтобы модули не плодили новые материалы
public static class Models
{
    static Shader litShader;
    static readonly Dictionary<Color, Material> cache = new Dictionary<Color, Material>();

    // Создаёт модель по имени файла без расширения, например "habitat"
    public static GameObject Spawn(string name, Vector3 pos, float scale = 1f, Transform parent = null)
    {
        var prefab = Resources.Load<GameObject>("Models/" + name);
        GameObject go = prefab != null ? Object.Instantiate(prefab) : Placeholder();

        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * scale;

        // Модели отбрасывают и принимают тени
        foreach (var r in go.GetComponentsInChildren<Renderer>())
        {
            r.shadowCastingMode = ShadowCastingMode.On;
            r.receiveShadows = true;
        }
        return go;
    }

    // Материал цвета с кэшем. Освещённый, принимает и отбрасывает тени (Built-in RP)
    public static Material Mat(Color c)
    {
        if (cache.TryGetValue(c, out var cached)) return cached;

        // Shader.Find в билде не находит шейдеры, на которые никто не ссылается: получался розовый экран.
        // Шейдер из папки Resources гарантированно попадает в сборку
        if (litShader == null) litShader = Resources.Load<Shader>("StellarLit");

        Material m;
        if (litShader != null)
        {
            m = new Material(litShader) { color = c };
        }
        else
        {
            Debug.LogError("Не найден Resources/StellarLit.shader");
            m = Fx.Solid(c);   // запасной вариант: без теней, но не розовый
        }

        cache[c] = m;
        return m;
    }

    // Заглушка жилого модуля: основание, корпус, крыша, иллюминаторы, боковой блок, антенна
    static GameObject Placeholder()
    {
        var root = new GameObject("Placeholder");
        var hull = new Color(0.46f, 0.52f, 0.6f);
        var dark = new Color(0.3f, 0.34f, 0.4f);
        var glass = new Color(0.2f, 0.95f, 1f);
        var warn = new Color(1f, 0.5f, 0.1f);

        Part(root.transform, new Vector3(0f, 0.12f, 0f), new Vector3(2.6f, 0.24f, 2.6f), dark);      // основание
        Part(root.transform, new Vector3(0f, 0.9f, 0f), new Vector3(1.9f, 1.2f, 1.6f), hull);        // корпус
        Part(root.transform, new Vector3(0f, 1.55f, 0f), new Vector3(2.0f, 0.1f, 1.7f), dark);       // крыша
        Part(root.transform, new Vector3(0f, 1.0f, 0.82f), new Vector3(1.6f, 0.18f, 0.05f), glass);  // иллюминаторы
        Part(root.transform, new Vector3(1.4f, 0.5f, 0f), new Vector3(0.9f, 0.9f, 1.2f), hull);      // боковой блок
        Part(root.transform, new Vector3(0.6f, 2.1f, 0f), new Vector3(0.05f, 0.9f, 0.05f), dark);    // антенна
        Part(root.transform, new Vector3(0.6f, 2.6f, 0f), new Vector3(0.14f, 0.14f, 0.14f), warn);   // огонёк на антенне
        return root;
    }

    static void Part(Transform parent, Vector3 pos, Vector3 size, Color color)
    {
        var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.transform.SetParent(parent, false);
        c.transform.localPosition = pos;
        c.transform.localScale = size;
        Object.Destroy(c.GetComponent<Collider>());
        c.GetComponent<Renderer>().sharedMaterial = Mat(color);
    }
}
