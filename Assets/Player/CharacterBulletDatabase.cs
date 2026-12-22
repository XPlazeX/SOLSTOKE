using System.Collections.Generic;
using DamageSystem;
using UnityEngine;

public class CharacterBulletDatabase : MonoBehaviour
{
    private sealed class Entry
    {
        public AttackObject AttackSample;
        public PullForObjects PullablePool;
    }

    private static readonly List<Entry> Entries = new List<Entry>();

    public void Initialize()
    {
        foreach (Entry entry in Entries)
        {
            if (entry.AttackSample != null)
            {
                Pool.Invalidate(entry.AttackSample);
                Destroy(entry.AttackSample.gameObject);
            }
            entry.PullablePool?.ClearPool();
        }
        Entries.Clear();
    }

    public static int InitializeAttackSample(AttackObject sample)
    {
        Entries.Add(new Entry { AttackSample = Pool.CreateSample(sample) });
        return Entries.Count - 1;
    }

    public static int InitializePullableObject(PullableObject sample)
    {
        Entries.Add(new Entry { PullablePool = new PullForObjects(sample) });
        return Entries.Count - 1;
    }

    public static AttackObject GetAttackObject(int index)
    {
        return Pool.Spawn(Entries[index].AttackSample);
    }

    public static AttackObject GetAttackObject(int index, Vector3 position, Quaternion rotation)
    {
        return Pool.Spawn(Entries[index].AttackSample, position, rotation);
    }

    public static AttackObject GetForChangeAttackObject(int index)
    {
        AttackObject sample = Entries[index].AttackSample;
        Pool.Invalidate(sample);
        return sample;
    }

    public static PullableObject GetPullableObject(int index)
    {
        Entry entry = Entries[index];
        if (entry.PullablePool != null)
            return entry.PullablePool.GetGameObject().GetComponent<PullableObject>();
        AttackObject attack = Pool.Spawn(entry.AttackSample);
        return attack != null ? attack.GetComponent<PullableObject>() : null;
    }

    public static PullableObject GetForChangePullableObject(int index)
    {
        Entry entry = Entries[index];
        if (entry.PullablePool != null)
        {
            entry.PullablePool.SampleChanged();
            return entry.PullablePool.Sample;
        }
        AttackObject sample = GetForChangeAttackObject(index);
        return sample != null ? sample.GetComponent<PullableObject>() : null;
    }
}
