using DamageSystem;
using UnityEngine;

public class MultiBarrelDevice : SimpleDevice
{
    [SerializeField] protected AttackObject attackObjectPrefab;
    [SerializeField] private float spread = 0;
    [Range(0, 1f)][SerializeField] protected float spreadBulletSpeed = 0;
    [SerializeField] private int[] barrelIndexes = new int[1] {0};
    [SerializeField] protected AudioClip soundWork;
    [SerializeField][Range(0, 1f)] private float volume = 1f;
    [SerializeField][Range(0, 2f)] private float startPitch = 1f;
    [SerializeField][Range(0, 3f)] private float pitchSpread = 0f;

    public float Spread => spread + RR.Get(RuntimeStat.MainWeaponFlatSpread);

    public override void Load()
    {
        base.Load();
        Pool.GetRuntimeTemplate(attackObjectPrefab, this);
    }

    protected override void StartRelease()
    {
        for (int i = 0; i < barrelIndexes.Length; i++)
        {
            SpawnBullet(WeaponRoot.PlayerBarrels[barrelIndexes[i]].position, 0f);
        }

        base.StartRelease();
    }

    protected void SpawnBullet(Vector3 position, float startRotation)
    {
        Quaternion rotation = Quaternion.Euler(0, 0, RR.Get(RuntimeStat.NoSpread) == 1 ? 0 : (startRotation + (Random.Range(-Spread, Spread) * RR.Get(RuntimeStat.SpreadMultiplier))));
        AttackObject attackObject = Pool.Spawn(attackObjectPrefab, position, rotation, this);

        if (attackObject is Bullet && spreadBulletSpeed != 0)
            ((Bullet)attackObject).MultiplySpeedParams(1f + Random.Range(-spreadBulletSpeed, spreadBulletSpeed));

        SoundPlayer.PlaySound(soundWork, volume, Random.Range(startPitch - pitchSpread, startPitch + pitchSpread));
    }
}
