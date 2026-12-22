using UnityEngine;

public abstract class PooledObject : MonoBehaviour
{
    private IObjectPool _ownerPool;
    public bool IsInUse { get; internal set; }

    public void SetOwnerPool(IObjectPool pool)
    {
        _ownerPool = pool;
    }

    public void OnTakenFromPool()
    {
        if (gameObject.activeInHierarchy)
        {
            IsInUse = true;
            ResetState();
        }
        else
        {
            gameObject.SetActive(true);
        }
    }

    public void Release()
    {
        if (_ownerPool == null)
        {
            IsInUse = false;
            Destroy(gameObject);
            return;
        }
        if (!IsInUse)
            return;

        IsInUse = false;
        _ownerPool.Release(this);
    }

    protected virtual void OnEnable()
    {
        IsInUse = true;
        ResetState();
    }

    protected virtual void OnDisable()
    {
        if (IsInUse && _ownerPool != null)
            Release();
        IsInUse = false;
    }

    protected virtual void ResetState() { }
}

public interface IObjectPool
{
    bool IsEmpty { get; }
    void Release(PooledObject obj);
    void Clear();
    void Retire();
}
