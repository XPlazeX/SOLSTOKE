using System;
using UnityEngine;

/// <summary>
/// A serialized table/key reference, resolved lazily in the current language.
/// </summary>
[Serializable]
public sealed class LocalizedString
{
    [SerializeField] private string _key = string.Empty;

    [NonSerialized] private string _cachedKey;
    [NonSerialized] private string _cachedValue;
    [NonSerialized] private int _cachedVersion;

    /// <summary>Resource path without language or extension, followed by /CODE.</summary>
    public string Key
    {
        get => _key ?? string.Empty;
        set => _key = value ?? string.Empty;
    }

    public string Value
    {
        get
        {
            if (string.IsNullOrEmpty(_key))
                return string.Empty;

            int version = LocalizedStringCache.Version;
            if (_cachedValue == null || _cachedVersion != version || _cachedKey != _key)
            {
                _cachedValue = LocalizedStringCache.Resolve(_key);
                _cachedKey = _key;
                _cachedVersion = version;
            }

            return _cachedValue;
        }
    }

    public LocalizedString() { }

    public LocalizedString(string key)
    {
        Key = key;
    }

    /// <summary>Release parsed tables and invalidate all resolved values.</summary>
    public static void ClearCache()
    {
        LocalizedStringCache.Clear();
    }

    public override string ToString() => Value;

    public static implicit operator string(LocalizedString value)
    {
        return value == null ? string.Empty : value.Value;
    }
}
