using System.Collections.Generic;
using UnityEngine;

// Compatibility for callers that still address Resources by numeric IDs.
public class GenericBulletDatabase : MonoBehaviour
{
    private static readonly Dictionary<int, Bullet> BulletSamples = new Dictionary<int, Bullet>();
    private static readonly Dictionary<int, LaserObject> LaserSamples = new Dictionary<int, LaserObject>();

    public bool Initialize()
    {
        foreach (Bullet sample in BulletSamples.Values)
        {
            Pool.Invalidate(sample);
            if (sample != null)
                Destroy(sample.gameObject);
        }
        foreach (LaserObject sample in LaserSamples.Values)
        {
            Pool.Invalidate(sample);
            if (sample != null)
                Destroy(sample.gameObject);
        }
        BulletSamples.Clear();
        LaserSamples.Clear();
        return true;
    }

    public static void PreloadBullet(int index) => Pool.Prewarm(GetBulletSample(index));
    public static void Preloadlaser(int index) => Pool.Prewarm(GetLaserSample(index));
    public static Bullet GetBullet(int index) => Pool.Spawn(GetBulletSample(index));
    public static LaserObject GetLaser(int index) => Pool.Spawn(GetLaserSample(index));

    public static Bullet GetForChangeBullet(int index)
    {
        Bullet sample = GetBulletSample(index);
        Pool.Invalidate(sample);
        return sample;
    }

    private static Bullet GetBulletSample(int index)
    {
        if (BulletSamples.TryGetValue(index, out Bullet sample) && sample != null)
            return sample;
        Bullet prefab = Resources.Load<Bullet>("Bullets/" + index) ?? Resources.Load<Bullet>("Bullets/0");
        sample = Pool.CreateSample(prefab);
        BulletSamples[index] = sample;
        return sample;
    }

    private static LaserObject GetLaserSample(int index)
    {
        if (LaserSamples.TryGetValue(index, out LaserObject sample) && sample != null)
            return sample;
        LaserObject prefab = Resources.Load<LaserObject>("Lasers/" + index) ?? Resources.Load<LaserObject>("Lasers/0");
        sample = Pool.CreateSample(prefab);
        LaserSamples[index] = sample;
        return sample;
    }
}
