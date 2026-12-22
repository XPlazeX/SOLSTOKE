using UnityEngine;

public class AlphaByPlayerCrucible : MonoBehaviour
{
    private SpriteRenderer _sr;
    float _minAlpha = 0f;

    private void Start() {
        _sr = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        if (_sr == null || Player.PlayerTransform == null) return;
        if (Crucible.IsDefeated)
        {
            _minAlpha += Time.deltaTime;
        }

        Color c = _sr.color;
        _sr.color = new Color(c.r, c.g, c.b, 
        Crucible.IsDefeated ? _minAlpha : (Player.PlayerTransform.position - Crucible.Position).magnitude / Crucible.Range100);
    }
}
