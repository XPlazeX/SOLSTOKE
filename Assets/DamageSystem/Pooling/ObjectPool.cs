using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class ObjectPool<T> : IObjectPool where T : PooledObject
{
    private readonly T _prefab;
    private readonly Transform _container;
    private readonly Stack<T> _available = new Stack<T>();
    private readonly HashSet<T> _availableObjects = new HashSet<T>();
    private readonly HashSet<T> _all = new HashSet<T>();
    private Transform _creationRoot;
    private bool _retired;

    public T Prefab => _prefab;
    public bool IsEmpty => _all.Count == 0;

    public ObjectPool(T prefab, Transform container = null, int prewarmCount = 0)
    {
        if (prefab == null)
            throw new ArgumentNullException(nameof(prefab));
        _prefab = prefab;
        _container = container;
        Prewarm(prewarmCount);
    }

    public void Prewarm(int count)
    {
        if (_retired)
            throw new InvalidOperationException("This pool has been retired.");
        while (_available.Count < count)
            ReturnInternal(CreateNew());
    }

    public T Get(Vector3 position, Quaternion rotation)
    {
        if (_retired)
            throw new InvalidOperationException("This pool has been retired.");

        T obj = null;
        while (_available.Count > 0 && obj == null)
        {
            obj = _available.Pop();
            _availableObjects.Remove(obj);
        }
        if (obj == null)
            obj = CreateNew();

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.OnTakenFromPool();
        return obj;
    }

    public void Release(PooledObject obj)
    {
        T typedObject = obj as T;
        if (typedObject == null || !_all.Contains(typedObject))
            return;
        ReturnInternal(typedObject);
    }

    private T CreateNew()
    {
        _all.RemoveWhere(candidate => candidate == null);
        if (_creationRoot == null)
        {
            GameObject root = new GameObject(_prefab.name + " Pool Factory");
            root.SetActive(false);
            root.transform.SetParent(_container, false);
            _creationRoot = root.transform;
        }

        // Awake and OnEnable run on the first spawn, at the requested position.
        T obj = Object.Instantiate(_prefab, _creationRoot);
        obj.gameObject.SetActive(false);
        obj.SetOwnerPool(this);
        obj.transform.SetParent(_container, false);
        _all.Add(obj);
        return obj;
    }

    private void ReturnInternal(T obj)
    {
        if (obj == null || !_availableObjects.Add(obj))
            return;

        obj.IsInUse = false;
        obj.gameObject.SetActive(false);
        if (_retired)
        {
            _availableObjects.Remove(obj);
            _all.Remove(obj);
            obj.SetOwnerPool(null);
            Object.Destroy(obj.gameObject);
            return;
        }
        _available.Push(obj);
    }

    public void Retire()
    {
        _retired = true;
        _all.RemoveWhere(candidate => candidate == null);
        foreach (T obj in _availableObjects)
        {
            if (obj == null)
                continue;
            _all.Remove(obj);
            obj.SetOwnerPool(null);
            Object.Destroy(obj.gameObject);
        }
        _available.Clear();
        _availableObjects.Clear();
        DestroyCreationRoot();
    }

    public void Clear()
    {
        foreach (T obj in _all)
        {
            if (obj == null)
                continue;
            obj.SetOwnerPool(null);
            Object.Destroy(obj.gameObject);
        }
        _all.Clear();
        _available.Clear();
        _availableObjects.Clear();
        DestroyCreationRoot();
    }

    private void DestroyCreationRoot()
    {
        if (_creationRoot != null)
            Object.Destroy(_creationRoot.gameObject);
        _creationRoot = null;
    }
}
