using UnityEngine;

// Built-in shaders have no built-in unscaled clock. Share one value across
// all materials, including stencil copies created by UI Mask.
public static class BackgroundColorizeTime
{
    private static readonly int UnscaledTimeId =
        Shader.PropertyToID("_UIBackgroundColorizeUnscaledTime");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        // Avoid duplicate subscriptions when Enter Play Mode skips domain reload.
        Canvas.willRenderCanvases -= UpdateTime;
        Canvas.willRenderCanvases += UpdateTime;
        UpdateTime();
    }

    private static void UpdateTime()
    {
        Shader.SetGlobalFloat(UnscaledTimeId, Time.unscaledTime);
    }
}
