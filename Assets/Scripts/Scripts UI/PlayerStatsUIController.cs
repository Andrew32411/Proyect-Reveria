using System.Collections.Generic;
using UnityEngine;

public enum StatType
{
    MaxHealth,
    AttackDamage,
    MoveSpeed,
    EnemiesDefeated,
    CoinsCollected
}

[System.Serializable]
public struct StatEntry
{
    public StatType statType;
    public float baseValue;
    public float bonusValue;

    public float FinalValue => baseValue + bonusValue;
}

public class PlayerStatsUIController : MonoBehaviour
{
    [SerializeField] private List<StatEntry> stats = new List<StatEntry>();

    private readonly Dictionary<StatType, int> indexByType = new Dictionary<StatType, int>();

    private void Awake()
    {
        RebuildLookup();
    }

    public void RebuildLookup()
    {
        indexByType.Clear();
        for (int i = 0; i < stats.Count; i++)
        {
            indexByType[stats[i].statType] = i;
        }
    }

    public void SetBaseStat(StatType type, float value)
    {
        if (!indexByType.TryGetValue(type, out int index))
        {
            return;
        }

        StatEntry entry = stats[index];
        entry.baseValue = value;
        stats[index] = entry;
    }

    public void SetBonusStat(StatType type, float bonus)
    {
        if (!indexByType.TryGetValue(type, out int index))
        {
            return;
        }

        StatEntry entry = stats[index];
        entry.bonusValue = bonus;
        stats[index] = entry;
    }

    public void IncrementStat(StatType type, float amount)
    {
        if (!indexByType.TryGetValue(type, out int index))
        {
            return;
        }

        StatEntry entry = stats[index];
        entry.baseValue += amount;
        stats[index] = entry;
    }

    public bool TryGetStat(StatType type, out StatEntry entry)
    {
        if (indexByType.TryGetValue(type, out int index))
        {
            entry = stats[index];
            return true;
        }

        entry = default;
        return false;
    }
}