using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Короткая UI-анимация при изменении ресурсов.
// Компонент сам не меняет игровые значения.
public class ResourceFly : MonoBehaviour
{
    RectTransform root;
    Font font;

    public static ResourceFly Create(RectTransform parent)
    {
        var rt = Fx.UI("ResourceFly", parent);
        Fx.Stretch(rt);
        rt.SetAsLastSibling();

        var effect = rt.gameObject.AddComponent<ResourceFly>();
        effect.root = rt;
        effect.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return effect;
    }

    public void Play(string label, Color color, Vector2 from, Vector2 to)
    {
        StartCoroutine(Animate(label, color, from, to));
    }

    IEnumerator Animate(string label, Color color, Vector2 from, Vector2 to)
    {
        var rt = Fx.UI("ResourceFlyText", root);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(420f, 64f);
        rt.anchoredPosition = from;

        var text = rt.gameObject.AddComponent<Text>();
        text.font = font;
        text.text = label;
        text.fontSize = 30;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.raycastTarget = false;

        const float duration = 0.85f;
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = t * t * (3f - 2f * t);
            rt.anchoredPosition = Vector2.LerpUnclamped(from, to, eased)
                                  + Vector2.up * Mathf.Sin(t * Mathf.PI) * 55f;
            text.color = new Color(color.r, color.g, color.b, 1f - t);
            yield return null;
        }

        Destroy(rt.gameObject);
    }
}
