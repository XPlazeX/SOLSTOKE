using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Registered modules, runtime templates and permanent combat modifications for the current scene.</summary>
public sealed class CombatObjectRegistry
{
    private sealed class Modifier
    {
        public Module Owner;
        public string Id;
        public Type TargetType;
        public CombatTagSet RequiredTags;
        public Action<Component> Apply;
    }

    private sealed class Target
    {
        public Component Root;
        public CombatTagSet Tags;
        public Action TemplateChanged;
        public bool Applying;
        public readonly HashSet<(Modifier modifier, Component component)> Applied =
            new HashSet<(Modifier modifier, Component component)>();

        public Component[] GetComponents(Type type)
        {
            if (TemplateChanged != null)
                return Root.GetComponentsInChildren(type, true);
            return type.IsInstanceOfType(Root) ? new[] { Root } : new Component[0];
        }
    }

    private readonly Dictionary<Component, Target> _targets = new Dictionary<Component, Target>();
    private readonly List<Modifier> _modifiers = new List<Modifier>();

    public static CombatObjectRegistry Current => Pool.GetService().Registry;

    public void Register(Module module)
    {
        if (module != null)
            RegisterTarget(module, CombatTags.FromSource(module), null);
    }

    internal void RegisterTemplate(PooledObject root, CombatTagSet tags, Action templateChanged)
    {
        RegisterTarget(root, tags, templateChanged);
    }

    private void RegisterTarget(Component root, CombatTagSet tags, Action templateChanged)
    {
        if (_targets.ContainsKey(root))
            return;

        RemoveDestroyedTargets();
        Target target = new Target { Root = root, Tags = tags, TemplateChanged = templateChanged };
        _targets.Add(root, target);
        ApplyModifiers(target);
    }

    internal void Unregister(Component root)
    {
        _targets.Remove(root);
    }

    /// <summary>Returns live modules and components of inactive runtime templates matching every required tag.</summary>
    public List<T> Find<T>(params CombatTag[] requiredTags) where T : Component
    {
        RemoveDestroyedTargets();
        CombatTagSet tags = CombatTagSet.Create(requiredTags);
        List<T> result = new List<T>();
        foreach (Target target in _targets.Values)
        {
            if (!target.Tags.ContainsAll(tags))
                continue;
            foreach (Component component in target.GetComponents(typeof(T)))
            {
                if (component != null)
                    result.Add((T)component);
            }
        }
        return result;
    }

    /// <summary>Applies an operation once per matching component, including targets registered later.</summary>
    public void RegisterModifier<T>(Module owner, string id, Action<T> apply, params CombatTag[] requiredTags)
        where T : Component
    {
        if (owner == null)
            throw new ArgumentNullException(nameof(owner));
        if (string.IsNullOrEmpty(id))
            throw new ArgumentException("A modifier ID is required.", nameof(id));
        if (apply == null)
            throw new ArgumentNullException(nameof(apply));

        foreach (Modifier modifier in _modifiers)
        {
            if (ReferenceEquals(modifier.Owner, owner) && modifier.Id == id)
                return;
        }

        _modifiers.Add(new Modifier
        {
            Owner = owner,
            Id = id,
            TargetType = typeof(T),
            RequiredTags = CombatTagSet.Create(requiredTags),
            Apply = component => apply((T)component)
        });

        RemoveDestroyedTargets();
        foreach (Target target in new List<Target>(_targets.Values))
            ApplyModifiers(target);
    }

    private void ApplyModifiers(Target target)
    {
        if (target.Root == null || target.Applying)
            return;

        target.Applying = true;
        bool changed = false;
        try
        {
            // A callback can register additional modifiers. Process those in registration order too.
            for (int i = 0; i < _modifiers.Count && target.Root != null; i++)
            {
                Modifier modifier = _modifiers[i];
                if (!target.Tags.ContainsAll(modifier.RequiredTags))
                    continue;

                foreach (Component component in target.GetComponents(modifier.TargetType))
                {
                    if (component == null || !target.Applied.Add((modifier, component)))
                        continue;
                    changed = true;
                    try
                    {
                        modifier.Apply(component);
                    }
                    catch (Exception exception)
                    {
                        Debug.LogException(exception, component);
                    }
                }
            }
        }
        finally
        {
            target.Applying = false;
            if (changed)
                target.TemplateChanged?.Invoke();
        }
    }

    private void RemoveDestroyedTargets()
    {
        List<Component> destroyed = null;
        foreach (Component component in _targets.Keys)
        {
            if (component != null)
                continue;
            if (destroyed == null)
                destroyed = new List<Component>();
            destroyed.Add(component);
        }
        if (destroyed != null)
        {
            foreach (Component component in destroyed)
                _targets.Remove(component);
        }
    }
}
