using UnityEngine;

public class EnemySpawnFormation : MonoBehaviour
{
    [SerializeField] private DamageBody[] formationBodies;

    public DamageBody[] Bodies => formationBodies;

    [ContextMenu("Collect Prefab Damage Bodies & Add EnemyHandles")]
    void ValidatePrefabDamageBodies()
    {
        DamageBody[] dbs = GetComponentsInChildren<DamageBody>();

        formationBodies = dbs;

        for (int i = 0; i < dbs.Length; i++)
        {
            EnemyHandle eh = dbs[i].GetComponent<EnemyHandle>();

            if (eh == null)
            {
                eh = dbs[i].gameObject.AddComponent<EnemyHandle>();
                eh.weight = 1f;
            }
        }

        Debug.Log($"Added EnemyHandles to {dbs.Length} Damage Bodies.");

#if UNITY_EDITOR
    UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
        gameObject.scene);
#endif
    }

    public void Release()
    {
        for (int i = 0; i < formationBodies.Length; i++)
        {
            formationBodies[i].transform.SetParent(null);
        }

        Destroy(gameObject);
    }
}
