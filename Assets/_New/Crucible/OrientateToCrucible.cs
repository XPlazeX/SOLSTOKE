using UnityEngine;

public class OrientateToCrucible : MonoBehaviour
{
    private void Update() {
        transform.up = (Crucible.Position - transform.position).normalized;
    }
}
