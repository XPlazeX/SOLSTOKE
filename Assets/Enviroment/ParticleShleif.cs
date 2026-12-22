using UnityEngine;

public class ParticleShleif : PullableObject
{
    private ParticleSystem _particleSystem;
    private TrailRenderer _trail;

    private void Start() {
        _particleSystem = GetComponent<ParticleSystem>();
        _trail = GetComponent<TrailRenderer>();

        if (_particleSystem == null)
            return;

        var pSMain = _particleSystem.main;
        pSMain.startRotation = -transform.eulerAngles.z * Mathf.Deg2Rad;
        
        _particleSystem.textureSheetAnimation.SetSprite(0, GetComponent<SpriteRenderer>().sprite);
        // var rendererPS = _particleSystem.GetComponent<ParticleSystemRenderer>();
        // rendererPS.material.mainTexture = GetComponent<SpriteRenderer>().sprite.texture;
    }

    protected override void SetDefaultStats()
    {
        if (_particleSystem != null)
        {
            var pSMain = _particleSystem.main;
            pSMain.startRotation = -transform.eulerAngles.z * Mathf.Deg2Rad;
        }
    }

    public void Toggle(bool tog)
    {
        if (_particleSystem == null)
            _particleSystem = GetComponent<ParticleSystem>();
        if (_trail == null)
            _trail = GetComponent<TrailRenderer>();

        if (_particleSystem != null)
        {
            var emission = _particleSystem.emission;
            emission.enabled = tog;

            if (tog && !_particleSystem.isPlaying)
                _particleSystem.Play();
        }

        if (_trail != null)
            _trail.emitting = tog;
    }


    protected override void OnDisable()
    {
        base.OnDisable();
        if (_particleSystem != null)
            _particleSystem.Clear();
        if (_trail != null)
            _trail.Clear();  
    }
}
