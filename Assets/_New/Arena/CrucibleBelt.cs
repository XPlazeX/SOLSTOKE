using UnityEngine;

public static class CrucibleBelt
{
    public static Vector3 GetBeltPosition(float minRadius, float maxRadius)
    {
        Vector3 center = Crucible.Position;

        if (minRadius > maxRadius)
        {
            throw new System.ArgumentException("minRadius не может быть больше maxRadius");
        }

        minRadius = Mathf.Max(0f, minRadius);

        float minAngle = Mathf.Asin(Mathf.Clamp(
            (Arena.XBorders.x - center.x) / minRadius,
            -1f, 1f));

        float maxAngle = Mathf.Asin(Mathf.Clamp(
            (Arena.XBorders.y - center.x) / minRadius,
            -1f, 1f));

        float angle = Random.Range(minAngle, maxAngle);
        float distance = Random.Range(minRadius, maxRadius);

        return center + new Vector3(
            Mathf.Sin(angle) * distance,
            Mathf.Cos(angle) * distance,
            0f);
    }
}
