using UnityEngine;

public class PlayerHealthOperatorModule : Module
{
    [SerializeField] private int hpBonus = 10;
    [SerializeField][Range(-1f, 10f)] private float hpPart = 0;

    private bool _getted = false;

    public override void Load()
    {
        if (_getted) return;
        PlayerHealthState phs = FindObjectOfType<PlayerHealthState>();

        if (hpBonus != 0)
        {
            if (hpBonus > 0) phs.AddMaxHP(hpBonus);
            else phs.LoseMaxHP(-hpBonus);
        }
        if (hpPart != 0f)
        {
            if (hpPart > 0f) phs.AddMaxHP(hpPart);
            else phs.LoseMaxHP(-hpPart);
        }
        _getted = true;
    }
}
