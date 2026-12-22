using UnityEngine;

public class FXModifier : MonoBehaviour
{
    public void SetTransformScale(float scale)
    {
        transform.localScale = Vector3.one * scale;
    }

    public void SetSpriteColor(Color col)
    {
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr == null) return;

        sr.color = col;
    }

    public void SetTrailColor(Color col)
    {
        Gradient g = new Gradient();
        g.SetKeys(new GradientColorKey[] {new GradientColorKey(col, 0f)}, new GradientAlphaKey[] {new GradientAlphaKey(1f, 0f)});

        TrailPrinter printer = GetComponentInChildren<TrailPrinter>(true);
        if (printer != null)
        {
            printer.SetTrailColor(g);
            return;
        }

        TrailRenderer tr = GetComponentInChildren<TrailRenderer>();
        if (tr == null) return;

        tr.colorGradient = g;
    }

    public void SetTrailLifetime(float lt)
    {
        TrailPrinter printer = GetComponentInChildren<TrailPrinter>(true);
        if (printer != null)
        {
            printer.SetTrailLifetime(lt);
            return;
        }

        TrailRenderer tr = GetComponentInChildren<TrailRenderer>();
        if (tr == null) return;

        tr.time = lt;
    }
}
