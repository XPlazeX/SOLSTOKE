using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpawnCardPool", menuName = "SpawnCardPool", order = 0)]
public class SpawnCardPool : ScriptableObject 
{
    [SerializeField] private SpawnCard[] spawnCards;

    public SpawnCard GetRandomSpawnCard(int currentProgressionStep)
    {
        List<SpawnCard> candidates = new List<SpawnCard>();
        float totalWeight = 0f;

        foreach (SpawnCard card in spawnCards)
        {
            if (card == null ||
                card.MinProgressionStep > currentProgressionStep ||
                card.SelectionWeight <= 0f)
            {
                continue;
            }

            candidates.Add(card);
            totalWeight += card.SelectionWeight;
        }

        if (candidates.Count == 0)
            return null;

        float roll = Random.Range(0f, totalWeight);

        foreach (SpawnCard card in candidates)
        {
            if (roll < card.SelectionWeight)
                return card;

            roll -= card.SelectionWeight;
        }

        return candidates[candidates.Count - 1];
    }
}
