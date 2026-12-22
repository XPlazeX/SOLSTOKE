using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class CombatTags : MonoBehaviour
{
    [SerializeField] private CombatTag[] tags = new CombatTag[0];

    private CombatTagSet _tagSet;

    public IReadOnlyList<CombatTag> Tags => tags;

    internal CombatTagSet TagSet => _tagSet ?? (_tagSet = CombatTagSet.Create(tags));

    public void SetTags(params CombatTag[] newTags)
    {
        SetTagSet(CombatTagSet.Create(newTags));
    }

    internal void SetTagSet(CombatTagSet tagSet)
    {
        _tagSet = tagSet;
        tags = tagSet.ToArray();
    }

    private void OnValidate()
    {
        _tagSet = null;
    }

    internal static CombatTagSet OnObject(Component component)
    {
        CombatTags marker = component.GetComponent<CombatTags>();
        return marker != null ? marker.TagSet : CombatTagSet.Empty;
    }

    // Follow the source's hierarchy up to the owning module or pooled object.
    internal static CombatTagSet FromSource(Component source)
    {
        CombatTagSet result = CombatTagSet.Empty;
        for (Transform current = source != null ? source.transform : null; current != null; current = current.parent)
        {
            result = result.Union(OnObject(current));
            if (current.GetComponent<Module>() != null || current.GetComponent<PooledObject>() != null)
                break;
        }
        return result;
    }

    internal static void Assign(Component target, CombatTagSet tagSet)
    {
        CombatTags marker = target.GetComponent<CombatTags>();
        if (marker == null && tagSet.Count > 0)
            marker = target.gameObject.AddComponent<CombatTags>();
        if (marker != null)
            marker.SetTagSet(tagSet);
    }
}

// Immutable, order-independent set used as part of a runtime template key.
internal sealed class CombatTagSet : IEquatable<CombatTagSet>
{
    public static readonly CombatTagSet Empty = new CombatTagSet(new HashSet<CombatTag>());

    private readonly HashSet<CombatTag> _tags;
    private readonly int _hashCode;

    public int Count => _tags.Count;

    private CombatTagSet(HashSet<CombatTag> tags)
    {
        _tags = tags;
        unchecked
        {
            foreach (CombatTag tag in tags)
                _hashCode += tag.GetInstanceID();
        }
    }

    public static CombatTagSet Create(IEnumerable<CombatTag> tags)
    {
        if (tags == null)
            return Empty;

        HashSet<CombatTag> set = new HashSet<CombatTag>();
        foreach (CombatTag tag in tags)
        {
            if (tag != null)
                set.Add(tag);
        }
        return set.Count == 0 ? Empty : new CombatTagSet(set);
    }

    public CombatTagSet Union(CombatTagSet other)
    {
        if (ContainsAll(other))
            return this;
        if (other.ContainsAll(this))
            return other;

        HashSet<CombatTag> combined = new HashSet<CombatTag>(_tags);
        combined.UnionWith(other._tags);
        return new CombatTagSet(combined);
    }

    public bool ContainsAll(CombatTagSet other) => _tags.IsSupersetOf(other._tags);

    public CombatTag[] ToArray()
    {
        CombatTag[] tags = new CombatTag[_tags.Count];
        _tags.CopyTo(tags);
        return tags;
    }

    public bool Equals(CombatTagSet other) => other != null && _tags.SetEquals(other._tags);
    public override bool Equals(object obj) => Equals(obj as CombatTagSet);
    public override int GetHashCode() => _hashCode;
}
