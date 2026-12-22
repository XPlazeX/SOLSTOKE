using UnityEngine;
using System.Collections;

public class BubbleBullet : Bullet
{
    [SerializeField] private string _targetTag;
    [SerializeField] private float _ramDelay;
    [SerializeField] private float _speedRam;

    private IEnumerator Bubbling()
    {
        yield return new WaitForSeconds(_ramDelay);
        GameObject target = GameObject.FindWithTag(_targetTag);
        if (target == null)
            yield break;
        transform.up = (target.transform.position - transform.position);
        base._speed = _speedRam;
    }

    protected override void ResetState()
    {
        base.ResetState();
        StartCoroutine(Bubbling());
    }
}
