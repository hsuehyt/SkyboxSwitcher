using UnityEngine;

public class SkyboxSwitcher : MonoBehaviour
{
    public Material skyboxMaterial;
    [Tooltip("Optional: set this if you want to restore the original skybox when this object is disabled.")]
    public bool restoreOnDisable = false;

    private static Material originalSkybox;

    void Awake()
    {
        if (originalSkybox == null) originalSkybox = RenderSettings.skybox;
    }

    void OnEnable()
    {
        if (skyboxMaterial != null)
        {
            RenderSettings.skybox = skyboxMaterial;
            DynamicGI.UpdateEnvironment(); // refresh ambient/reflections if needed
        }
    }

    void OnDisable()
    {
        if (restoreOnDisable && originalSkybox != null)
        {
            RenderSettings.skybox = originalSkybox;
            DynamicGI.UpdateEnvironment();
        }
    }
}
