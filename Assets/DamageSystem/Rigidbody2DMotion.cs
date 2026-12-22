using UnityEngine;

public static class Rigidbody2DMotion
{
    public static Rigidbody2D Configure(Component owner)
    {
        Rigidbody2D body = owner.GetComponent<Rigidbody2D>();
        if (body == null)
        {
            body = owner.gameObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
        }
        else if (body.bodyType == RigidbodyType2D.Static)
        {
            body.bodyType = RigidbodyType2D.Kinematic;
        }

        body.gravityScale = 0f;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        return body;
    }

    public static void Synchronize(Rigidbody2D body)
    {
        body.position = body.transform.position;
        body.rotation = body.transform.eulerAngles.z;
        body.velocity = Vector2.zero;
        body.angularVelocity = 0f;
    }

    // Use the simulation rotation in FixedUpdate, not the interpolated Transform.
    public static Vector3 UpOf(Rigidbody2D body)
    {
        return Quaternion.Euler(0f, 0f, body.rotation) * Vector3.up;
    }

    public static void MoveUp(Rigidbody2D body, Vector3 direction)
    {
        if (direction.x * direction.x + direction.y * direction.y <= Mathf.Epsilon)
            return;

        body.MoveRotation(Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f);
    }

    public static Vector3 PositionOf(Transform target)
    {
        if (target == null)
            return Vector3.zero;
        Rigidbody2D body = target.GetComponentInParent<Rigidbody2D>();
        if (body == null)
            return target.position;
        return (Vector3)body.position + (target.position - body.transform.position);
    }
}
