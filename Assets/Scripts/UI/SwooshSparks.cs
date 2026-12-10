using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Sprays sparks where the swoosh's radial fill edge meets the border of the wave.
/// Only reads the fill, so it follows whatever animates it.
/// </summary>
[RequireComponent(typeof(Image))]
public class SwooshSparks : MonoBehaviour
{
    [Tooltip("Sparks spread across one full reveal")]
    [SerializeField] int sparkCount = 120;

    [Tooltip("Seconds each spark lives")]
    [SerializeField] float lifetime = 0.6f;

    [Tooltip("Spark size in canvas units")]
    [SerializeField] float size = 16f;

    [Tooltip("Top speed in canvas units per second")]
    [SerializeField] float speed = 220f;

    [SerializeField] Color color = Color.white;

    [Tooltip("Optional. Leave empty for a plain diamond")]
    [SerializeField] Sprite sparkSprite;

    class Spark
    {
        public Image image;
        public Vector3 velocity;
        public float age;
    }

    Image swoosh;
    List<Spark> sparks = new List<Spark>();
    float lastFill;
    float owed;

    void Awake()
    {
        swoosh = GetComponent<Image>();
    }

    void OnEnable()
    {
        //start full so nothing sprays until the animation drops the fill to 0
        lastFill = 1f;
        owed = 0f;

        if (!swoosh.sprite.texture.isReadable)
        {
            Debug.LogWarning("SwooshSparks needs Read/Write enabled on " + swoosh.sprite.texture.name, this);
            enabled = false;
        }
    }

    void OnDisable()
    {
        foreach (Spark spark in sparks)
        {
            spark.age = lifetime;
            spark.image.gameObject.SetActive(false);
        }
    }

    //LateUpdate so the Animator has already moved the fill this frame
    void LateUpdate()
    {
        float fill = Mathf.Clamp01(swoosh.fillAmount);
        if (fill > lastFill)
        {
            owed += (fill - lastFill) * sparkCount;
            for (; owed >= 1f; owed--)
            {
                //spread sparks over everything the fill covered this frame
                if (FindBorder(Mathf.Lerp(lastFill, fill, Random.value), out Vector3 point))
                    Spawn(point);
            }
        }
        lastFill = fill;

        foreach (Spark spark in sparks)
        {
            if (spark.age >= lifetime)
                continue;

            spark.age += Time.unscaledDeltaTime;
            float left = Mathf.Clamp01(1f - spark.age / lifetime);
            spark.image.transform.localPosition += spark.velocity * Time.unscaledDeltaTime;
            spark.image.rectTransform.sizeDelta = Vector2.one * size * left;
            spark.image.color = new Color(color.r, color.g, color.b, color.a * left);
            spark.image.gameObject.SetActive(left > 0f);
        }
    }

    //walks the Radial 90 fill edge out from its origin corner and returns where it crosses the wave's border
    bool FindBorder(float fill, out Vector3 point)
    {
        //same math Image uses to cut a Radial 90 fill
        int corner = swoosh.fillOrigin;
        bool invert = swoosh.fillClockwise != (corner % 2 == 1);
        float angle = (invert ? 1f - fill : fill) * 90f * Mathf.Deg2Rad;
        float cos = Mathf.Cos(angle);
        float sin = Mathf.Sin(angle);
        float longest = Mathf.Max(cos, sin);

        //corners in 0-1 image space: 0 bottom left, 1 top left, 2 top right, 3 bottom right
        Vector2 from = new Vector2(corner / 2, corner == 1 || corner == 2 ? 1 : 0);
        Vector2 opposite = Vector2.one - from;
        Vector2 to = new Vector2(Mathf.Lerp(from.x, opposite.x, cos / longest), Mathf.Lerp(from.y, opposite.y, sin / longest));

        Texture2D texture = swoosh.sprite.texture;
        bool startsOpaque = texture.GetPixelBilinear(from.x, from.y).a > 0.5f;
        for (float t = 0.01f; t <= 1f; t += 0.01f)
        {
            Vector2 uv = Vector2.Lerp(from, to, t);
            if (texture.GetPixelBilinear(uv.x, uv.y).a > 0.5f == startsOpaque)
                continue;

            Rect rect = swoosh.rectTransform.rect;
            point = new Vector3(rect.x + uv.x * rect.width, rect.y + uv.y * rect.height);
            return true;
        }

        point = default;
        return false;
    }

    void Spawn(Vector3 point)
    {
        Spark spark = sparks.Find(s => s.age >= lifetime);
        if (spark == null)
        {
            spark = new Spark { image = new GameObject("Spark", typeof(Image)).GetComponent<Image>() };
            spark.image.transform.SetParent(transform, false);
            spark.image.sprite = sparkSprite;
            spark.image.raycastTarget = false;
            if (sparkSprite == null)
                spark.image.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            sparks.Add(spark);
        }

        spark.age = 0f;
        spark.velocity = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(0.4f, 1f)) * speed;
        spark.image.transform.localPosition = point;
    }
}
