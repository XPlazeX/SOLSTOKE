using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class ColorFilterUI : MonoBehaviour
{
    [SerializeField] private Image filterImage;
    [SerializeField, Range(0f, 1f)] private float topNoizeStrength = 0.003f;
    [SerializeField, Min(0f)] private float animationTime = 0.3f;
    [SerializeField] private Transform backParent;
    [SerializeField] private Transform frontparent;

    private static readonly int StrengthId = Shader.PropertyToID("_Strength");
    private static readonly int NoiseStrengthId = Shader.PropertyToID("_NoiseStrength");

    private RectTransform _rectTransform;
    private Material _originalMaterial;
    private Material _runtimeMaterial;
    private Coroutine _transition;

    public void TransitionTo(Color color, bool isFront)
    {
        if (!Initialize()) return;

        Transform targetParent = isFront ? frontparent : backParent;
        if (targetParent == null)
        {
            Debug.LogError("ColorFilterUI: assign both hierarchy parents.", this);
            return;
        }

        StopTransition();

        bool wasVisible = filterImage.gameObject.activeInHierarchy && filterImage.color.a > 0f;
        bool changeParent = _rectTransform.parent != targetParent;
        float duration = Mathf.Max(0f, animationTime);

        // A disabled panel must appear from zero rather than pop into view.
        if (!filterImage.gameObject.activeInHierarchy)
            ApplyState(TransparentColor(), 0f, 0f);

        if (duration <= 0f)
        {
            MoveToParent(targetParent);
            filterImage.gameObject.SetActive(true);
            ApplyState(color, 1f, Mathf.Clamp01(topNoizeStrength));
            return;
        }

        if (!changeParent || !wasVisible)
            MoveToParent(targetParent);

        filterImage.gameObject.SetActive(true);
        _transition = StartCoroutine(Show(color, targetParent, changeParent && wasVisible, duration));
    }

    public void Clear()
    {
        if (!Initialize()) return;

        StopTransition();
        float duration = Mathf.Max(0f, animationTime);
        if (!filterImage.gameObject.activeInHierarchy || duration <= 0f)
        {
            ApplyState(TransparentColor(), 0f, 0f);
            filterImage.gameObject.SetActive(false);
            return;
        }

        _transition = StartCoroutine(FadeAndDisable(duration));
    }

    private bool Initialize()
    {
        if (_runtimeMaterial != null) return true;

        if (filterImage == null) filterImage = GetComponent<Image>();
        if (filterImage == null)
        {
            Debug.LogError("ColorFilterUI: assign the controlled Image.", this);
            return false;
        }

        Material source = filterImage.material;
        if (!source.HasProperty(StrengthId) || !source.HasProperty(NoiseStrengthId))
        {
            Debug.LogError("ColorFilterUI: the Image needs the BackgroundColorize material.", this);
            return false;
        }

        _rectTransform = filterImage.rectTransform;
        _originalMaterial = source;
        _runtimeMaterial = new Material(source);
        filterImage.material = _runtimeMaterial;
        StretchToParent();
        return true;
    }

    private IEnumerator Show(Color color, Transform targetParent, bool changeParent, float duration)
    {
        if (changeParent)
        {
            duration *= 0.5f;
            yield return FadeTo(TransparentColor(), 0f, 0f, duration);
            MoveToParent(targetParent);
        }

        yield return FadeTo(color, 1f, Mathf.Clamp01(topNoizeStrength), duration);
        _transition = null;
    }

    private IEnumerator FadeAndDisable(float duration)
    {
        yield return FadeTo(TransparentColor(), 0f, 0f, duration);
        _transition = null;
        filterImage.gameObject.SetActive(false);
    }

    private IEnumerator FadeTo(Color color, float strength, float noiseStrength, float duration)
    {
        Color startColor = filterImage.color;
        float startStrength = _runtimeMaterial.GetFloat(StrengthId);
        float startNoiseStrength = _runtimeMaterial.GetFloat(NoiseStrengthId);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            yield return null;
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            ApplyState(Color.Lerp(startColor, color, t),
                Mathf.Lerp(startStrength, strength, t),
                Mathf.Lerp(startNoiseStrength, noiseStrength, t));
        }

        ApplyState(color, strength, noiseStrength);
    }

    private Color TransparentColor()
    {
        Color color = filterImage.color;
        color.a = 0f;
        return color;
    }

    private void ApplyState(Color color, float strength, float noiseStrength)
    {
        filterImage.color = color;
        SetMaterialState(_runtimeMaterial, strength, noiseStrength);

        // A parent Mask can make UI render with a separate stencil material.
        Material renderingMaterial = filterImage.materialForRendering;
        if (renderingMaterial != _runtimeMaterial)
            SetMaterialState(renderingMaterial, strength, noiseStrength);
    }

    private static void SetMaterialState(Material material, float strength, float noiseStrength)
    {
        material.SetFloat(StrengthId, strength);
        material.SetFloat(NoiseStrengthId, noiseStrength);
    }

    private void MoveToParent(Transform parent)
    {
        if (_rectTransform.parent == parent) return;

        _rectTransform.SetParent(parent, false);
        StretchToParent();
    }

    private void StretchToParent()
    {
        _rectTransform.localRotation = Quaternion.identity;
        _rectTransform.localScale = Vector3.one;
        _rectTransform.anchorMin = Vector2.zero;
        _rectTransform.anchorMax = Vector2.one;
        _rectTransform.sizeDelta = Vector2.zero;
        _rectTransform.anchoredPosition3D = Vector3.zero;
    }

    private void StopTransition()
    {
        if (_transition == null) return;

        StopCoroutine(_transition);
        _transition = null;
    }

    private void OnDisable()
    {
        StopTransition();
    }

    private void OnDestroy()
    {
        if (_runtimeMaterial == null) return;

        if (filterImage != null && filterImage.material == _runtimeMaterial)
            filterImage.material = _originalMaterial;

        Destroy(_runtimeMaterial);
    }
}
