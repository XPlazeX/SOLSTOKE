using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class SpawnerMine : MonoBehaviour
{
    // [SerializeField] private DamageBody spawningDamageBody;
    [FormerlySerializedAs("spawningDamageBody")][SerializeField] private GameObject spawningGameObject;
    [SerializeField] private bool setChildGameObject;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private bool animateScale = false;
    [SerializeField] private float startScale = 0.8f;
    [SerializeField] private float animationTime = 1f;
    [SerializeField] private AnimationCurve animationCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));
    [SerializeField] private UnityEvent onSpawned;

    private float _animationTimer;
    private Transform _animatingTransform;
    private Vector3 _targetScale;

    public void InitSpawn()
    {
        Spawn();
    }

    private void Spawn()
    {
        if (spawningGameObject == null || spawnPoint == null)
            return;

        Transform t = null;

        if (spawningGameObject.GetComponent<DamageBody>() != null)
        {
            DamageBody enemy = EnemySpawner.Spawn(spawningGameObject.GetComponent<DamageBody>(), spawnPoint.position).Body;
            if (enemy == null)
                return;
            t = enemy.transform;
        }
        else
        {
            t = Instantiate(spawningGameObject, spawnPoint).transform;
        }

        if (!setChildGameObject)
        {
            t.SetParent(null);
        } else
        {
            t.SetParent(spawnPoint);
        }
        t.gameObject.SetActive(true);

        if (animateScale && animationTime > 0f)
        {
            _animatingTransform = t.transform;
            _targetScale = t.localScale;
            _animatingTransform.localScale = _targetScale * startScale;
            _animationTimer = 0f;
        }
        onSpawned?.Invoke();
    }

    void Update()
    {
        if (_animationTimer > animationTime || _animatingTransform == null) return;

        _animationTimer += Time.deltaTime;

        if (_animationTimer >= animationTime)
        {
            _animatingTransform.localScale = _targetScale;
            _animatingTransform = null;
            return;
        }

        _animatingTransform.localScale = _targetScale * Mathf.Lerp(startScale, 1f, animationCurve.Evaluate(_animationTimer / animationTime));
    }
}
