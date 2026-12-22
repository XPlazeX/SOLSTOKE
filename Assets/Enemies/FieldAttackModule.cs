using System.Collections;
using UnityEngine;

public class FieldAttackModule : MonoBehaviour
{
    [SerializeField] private float _waitTime;
    [SerializeField] private float _attackReload;
    [SerializeField] private FieldAttackObject[] _attackObjects = new FieldAttackObject[0];

    private float _aggro => RR.Get(RuntimeStat.EnemyAggresionMultiplier);

    private void OnEnable() {
        StartCoroutine(Firing());
    }


    private IEnumerator Firing()
    {
        yield return new WaitForSeconds(SceneStatics.MultiplyByChaos(_waitTime / _aggro));

        while (true)
        {
            for (int i = 0; i < _attackObjects.Length; i++)
            {
                for (int j = 0; j < Mathf.Floor((float)_attackObjects[i].Cycles * _aggro); j++)
                {
                    _attackObjects[i].Fire(this);

                    yield return new WaitForSeconds(SceneStatics.MultiplyByChaos(_attackObjects[i].TimeBetweenCycles / _aggro));
                }

                yield return new WaitForSeconds(SceneStatics.MultiplyByChaos(_attackObjects[i].TimeCooling / _aggro));
            }

            yield return new WaitForSeconds(SceneStatics.MultiplyByChaos(_attackReload / _aggro));
        }
    }

    [System.Serializable]
    public class FieldAttackObject
    {
        [SerializeField] private float _foresight = 0f;
        [SerializeField] private int _cycles = 1;
        [SerializeField] private float _timeBetweenCycles;
        [SerializeField] private float _timeCooling = 0;
        [Space()]
        [SerializeField] private Bullet _bulletSample;
        [Space()]
        [SerializeField] private int _bulletsPerFire = 1;
        [SerializeField] private Vector3 _fixedVector2Step;
        [SerializeField] private Vector3 _randomVector2Step;

        public int Cycles => _cycles;
        public float TimeBetweenCycles => _timeBetweenCycles;
        public float TimeCooling => _timeCooling;

        public void Fire(Component source = null)
        {
            if (_bulletSample == null)
                return;
            SpawnBullets(Player.GetPlayerPosition(_foresight), source);
        }

        private void SpawnBullets(Vector3 position, Component source)
        {

            Vector3 startPos = position;

            startPos += -_fixedVector2Step * (0.5f * (_bulletsPerFire - 1));

            for (int i = 0; i < _bulletsPerFire; i++)
            {
                Vector3 spawnPosition = startPos + new Vector3(Random.Range(-_randomVector2Step.x, _randomVector2Step.x), Random.Range(-_randomVector2Step.y, _randomVector2Step.y), 0f);
                Pool.Spawn(_bulletSample, spawnPosition, Quaternion.identity, source);

                startPos += _fixedVector2Step;

            }   
        }
    }
}

// HHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHH


