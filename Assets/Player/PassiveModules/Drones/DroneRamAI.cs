using UnityEngine;

public class DroneRamAI : RamAI
{
    [Space()]
    [SerializeField] private string _targetTag;

    public override void FindPlayer()
    {
        _player = GetNearestTransformWithTag(_targetTag);
    }

    protected override void CorrectRotation()
    {
        if (_player == null)
            FindPlayer();
    }

    protected override void SetTarget()
    {
        Transform target = GetNearestTransformWithTag(_targetTag);
        if (target == null)
        {
            _targetPosition = ((Rigidbody2DMotion.PositionOf(Player.PlayerTransform) - AiPosition).normalized * _ramDistance * Mobility) + AiPosition;
        } else
        {
            _targetPosition = ((Rigidbody2DMotion.PositionOf(target) - AiPosition).normalized * _ramDistance * Mobility) + AiPosition;
        }

        float secondaryOffset = SceneStatics.MultiplyByChaos(SceneStatics.ChaosMultiplier) * 5f;
        _targetPosition += new Vector3(Random.Range(-secondaryOffset, secondaryOffset), Random.Range(-secondaryOffset, secondaryOffset), 0f);
    }

    private Transform GetNearestTransformWithTag(string targetTag)
    {
        GameObject[] allTargets = GameObject.FindGameObjectsWithTag(targetTag);
        Transform nearestTarget = null;
        float minDistance = 10000f;

        for (int i = 0; i < allTargets.Length; i++)
        {
            float distance = (Rigidbody2DMotion.PositionOf(allTargets[i].transform) - Rigidbody2DMotion.PositionOf(transform)).magnitude;
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestTarget = allTargets[i].transform;
            }
        }

        return nearestTarget;
    }
}
