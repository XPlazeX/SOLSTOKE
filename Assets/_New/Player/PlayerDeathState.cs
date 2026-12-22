using UnityEngine;

public class PlayerDeathState : MonoBehaviour
{
    [SerializeField] private RRModifiersBlock deathPenaltyModifiersBlock;

    private bool _dead;

    public bool IsDead => _dead;

    public void SetDeathPenalty(bool dead)
    {
        if (dead == _dead) return;

        if (dead)
        {
            deathPenaltyModifiersBlock.Cast();
        }
        else
        {
            deathPenaltyModifiersBlock.Uncast();
        }

        _dead = dead;
    }
}
