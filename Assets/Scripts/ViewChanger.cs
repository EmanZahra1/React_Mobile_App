using System.Collections;
using UnityEngine;

public class ViewChanger : MonoBehaviour
{
    [Header("Time Interval")]
    public float minInterval = 1f;
    public float maxInterval = 5f;

    [Header("Brightness Range")]
    public float minBrightness = 0.3f;
    public float maxBrightness = 0.8f;

    void Start()
    {
        // Ensure camera is set to render skybox
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.clearFlags = CameraClearFlags.Skybox;
        }
        
        StartCoroutine(ChangeViewRoutine());
    }

    IEnumerator ChangeViewRoutine()
    {
        while (true)
        {
            ChangeSkyboxColor();

            float waitTime = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(waitTime);
        }
    }

    void ChangeSkyboxColor()
    {
        Color randomColor = GetRandomColor();
        
        // Try different skybox properties for compatibility
        RenderSettings.skybox.SetColor("_Tint", randomColor);
        RenderSettings.skybox.SetColor("_SkyTint", randomColor);
        RenderSettings.skybox.SetColor("_GroundColor", randomColor);
        
        DynamicGI.UpdateEnvironment();
    }

    Color GetRandomColor()
    {
        // Generate actual random RGB colors instead of grayscale
        return new Color(
            Random.Range(minBrightness, maxBrightness),
            Random.Range(minBrightness, maxBrightness),
            Random.Range(minBrightness, maxBrightness)
        );
    }
}
