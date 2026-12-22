using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RuntimeStatDefaults", menuName = "BEACONFALL/RR Runtime Stat Defaults")]
public class RuntimeStatDefaultsAsset : ScriptableObject
{
    [SerializeField] private List<Entry> entries = new List<Entry>();
    public IReadOnlyList<Entry> Entries => entries;

    [Serializable]
    public class Entry
    {
        public RuntimeStat stat;
        public float value = 1f;
        public RuntimeStatGroup group = RuntimeStatGroup.Player;
    }
}
