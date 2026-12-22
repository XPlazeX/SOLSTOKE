using System;
using System.Collections.Generic;
using UnityEngine;

public class PoolService : MonoBehaviour
{
    private sealed class RuntimeTemplate
    {
        public PooledObject Original;
        public PooledObject Sample;
        public CombatTagSet Tags;
        public ObjectPool<PooledObject> Pool;
    }

    public static PoolService Instance { get; private set; }

    public CombatObjectRegistry Registry { get; } = new CombatObjectRegistry();

    private readonly Dictionary<(PooledObject prefab, CombatTagSet tags), RuntimeTemplate> _templates =
        new Dictionary<(PooledObject prefab, CombatTagSet tags), RuntimeTemplate>();
    private readonly Dictionary<PooledObject, RuntimeTemplate> _templatesBySample =
        new Dictionary<PooledObject, RuntimeTemplate>();
    private readonly List<IObjectPool> _retiredPools = new List<IObjectPool>();

    [SerializeField] private Transform _poolRoot;
    private Transform _sampleRoot;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public T Get<T>(T prefab, Vector3 position, Quaternion rotation, int prewarm = 0, Component source = null) where T : PooledObject
    {
        return (T)GetOrCreatePool(prefab, prewarm, source).Get(position, rotation);
    }

    internal T CreateSample<T>(T prefab) where T : PooledObject
    {
        if (_sampleRoot == null)
        {
            GameObject root = new GameObject("Runtime Pool Templates");
            root.SetActive(false);
            root.transform.SetParent(transform, false);
            _sampleRoot = root.transform;
        }
        T sample = Instantiate(prefab, _sampleRoot);
        sample.gameObject.SetActive(false);
        return sample;
    }

    public T GetRuntimeTemplate<T>(T prefab, Component source = null) where T : PooledObject
    {
        return (T)ResolveTemplate(prefab, source).Sample;
    }

    private RuntimeTemplate ResolveTemplate(PooledObject prefab, Component source)
    {
        if (prefab == null)
            throw new ArgumentNullException(nameof(prefab));

        CombatTagSet tags = CombatTags.FromSource(source);
        if (_templatesBySample.TryGetValue(prefab, out RuntimeTemplate sampleTemplate))
        {
            tags = tags.Union(sampleTemplate.Tags);
            prefab = sampleTemplate.Original;
        }
        tags = tags.Union(CombatTags.OnObject(prefab));

        var key = (prefab: prefab, tags: tags);
        if (_templates.TryGetValue(key, out RuntimeTemplate existing))
        {
            if (existing.Sample != null)
                return existing;
            RemoveTemplate(existing);
        }

        PooledObject sample = CreateSample(prefab);
        CombatTags.Assign(sample, tags);
        RuntimeTemplate template = new RuntimeTemplate { Original = prefab, Sample = sample, Tags = tags };
        _templates.Add(key, template);
        _templatesBySample.Add(sample, template);
        Registry.RegisterTemplate(sample, tags, () => RetirePool(template));
        return template;
    }

    public ObjectPool<PooledObject> GetOrCreatePool<T>(T prefab, int prewarm = 0, Component source = null) where T : PooledObject
    {
        RuntimeTemplate template = ResolveTemplate(prefab, source);
        Transform container = _poolRoot != null ? _poolRoot : transform;
        if (template.Pool == null)
            template.Pool = new ObjectPool<PooledObject>(template.Sample, container);
        template.Pool.Prewarm(prewarm);
        return template.Pool;
    }

    public PooledObject GetTemplateRoot(Component component)
    {
        for (Transform current = component != null ? component.transform : null; current != null; current = current.parent)
        {
            foreach (PooledObject root in current.GetComponents<PooledObject>())
            {
                if (_templatesBySample.ContainsKey(root))
                    return root;
            }
        }
        return null;
    }

    public void Invalidate(PooledObject prefab)
    {
        if (ReferenceEquals(prefab, null))
            return;

        // A runtime template can be edited in place and used by the next pool.
        if (_templatesBySample.TryGetValue(prefab, out RuntimeTemplate template))
        {
            RetirePool(template);
            return;
        }

        // Legacy callers can edit their own source sample after invalidating it.
        // Recreate its derived templates from that source on the next request.
        List<RuntimeTemplate> affected = new List<RuntimeTemplate>();
        foreach (RuntimeTemplate candidate in _templates.Values)
        {
            if (candidate.Original == prefab)
                affected.Add(candidate);
        }
        foreach (RuntimeTemplate candidate in affected)
            RemoveTemplate(candidate);
    }

    private void RemoveTemplate(RuntimeTemplate template)
    {
        RetirePool(template);
        Registry.Unregister(template.Sample);
        _templates.Remove((template.Original, template.Tags));
        _templatesBySample.Remove(template.Sample);
        if (template.Sample != null)
            Destroy(template.Sample.gameObject);
    }

    private void RetirePool(RuntimeTemplate template)
    {
        if (template.Pool == null)
            return;

        IObjectPool pool = template.Pool;
        template.Pool = null;
        pool.Retire();
        if (!pool.IsEmpty)
            _retiredPools.Add(pool);
        _retiredPools.RemoveAll(retired => retired.IsEmpty);
    }

    public void ClearAll()
    {
        foreach (RuntimeTemplate template in _templates.Values)
        {
            template.Pool?.Clear();
            Registry.Unregister(template.Sample);
            if (template.Sample != null)
                Destroy(template.Sample.gameObject);
        }
        foreach (IObjectPool pool in _retiredPools)
            pool.Clear();
        _templates.Clear();
        _templatesBySample.Clear();
        _retiredPools.Clear();
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;
        ClearAll();
        Instance = null;
    }
}

public static class Pool
{
    public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, Component source = null) where T : PooledObject
    {
        return prefab != null ? GetService().Get(prefab, position, rotation, source: source) : null;
    }

    public static T Spawn<T>(T prefab) where T : PooledObject
    {
        return Spawn(prefab, Vector3.zero, Quaternion.identity);
    }

    public static T Spawn<T>(T prefab, Component source) where T : PooledObject
    {
        return Spawn(prefab, Vector3.zero, Quaternion.identity, source);
    }

    public static void Prewarm<T>(T prefab, int count = 1, Component source = null) where T : PooledObject
    {
        if (prefab != null)
            GetService().GetOrCreatePool(prefab, count, source);
    }

    public static void Invalidate(PooledObject prefab)
    {
        if (PoolService.Instance != null)
            PoolService.Instance.Invalidate(prefab);
    }

    public static T CreateSample<T>(T prefab) where T : PooledObject
    {
        return prefab != null ? GetService().CreateSample(prefab) : null;
    }

    public static T GetRuntimeTemplate<T>(T prefab, Component source = null) where T : PooledObject
    {
        return prefab != null ? GetService().GetRuntimeTemplate(prefab, source) : null;
    }

    public static PooledObject GetTemplateRoot(Component component)
    {
        return PoolService.Instance != null ? PoolService.Instance.GetTemplateRoot(component) : null;
    }

    internal static PoolService GetService()
    {
        if (PoolService.Instance == null)
            new GameObject("Combat Pools").AddComponent<PoolService>();
        return PoolService.Instance;
    }
}