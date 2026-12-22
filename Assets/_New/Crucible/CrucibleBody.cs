using DamageSystem;
using UnityEngine;

public class CrucibleBody : MonoBehaviour, IDamagable
{
    [SerializeField] private DamageKey _damageKey = DamageKey.Player;
    [SerializeField] private int contactDamage = 100;

    public DamageKey KeyDamage => _damageKey;

    public bool TakeDamage(DamageBundle damageBundle, out bool killed)
    {
        if (damageBundle == null 
            || (damageBundle.damageKey != _damageKey && damageBundle.damageKey != DamageKey.Everything) 
            || !damageBundle.Legitime)
        {
            killed = false;
            return false;
        }

        // Debug.Log("CrucibleBody: Taking damage: " + damageBundle.damageValue + " from key: " + damageBundle.damageKey);
        Crucible.TakeDamage(damageBundle);

        killed = false;
        return true;
    }

    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.GetComponent<Hover>() != null)
            return;

        DamageBody damageBody = other.GetComponent<DamageBody>();

        if ((damageBody == null) || (damageBody.KeyDamage == _damageKey) || (damageBody.KeyDamage == DamageSystem.DamageKey.Unvulnerable))
            return;

        int crucibleDamage = damageBody.CrucibleDamage;

        if (crucibleDamage > 0)
        {
            TakeDamage(new DamageBundle
            {
                damageKey = DamageKey.Everything,
                crucibleDamage = crucibleDamage,
                ignoreOneShotProtection = true
            }, out bool iskilled);
        }

        damageBody.TakeDamage(new DamageBundle
        {
            damageKey = DamageKey.Everything,
            damageValue = contactDamage,
            damageTag = DamageTag.Crucible,
            ignoreOneShotProtection = true,
        }, out bool killed);
        
    }
}
