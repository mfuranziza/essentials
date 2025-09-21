using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Day/Night Cycle Settings")]
    [Tooltip("Duration of a full day in seconds")]
    public float dayDurationInSeconds = 60f;
    
    [Header("Sun Rotation Settings")]
    [Tooltip("Starting rotation of the sun (noon position)")]
    public Vector3 noonRotation = new Vector3(90f, 0f, 0f);
    
    [Header("Optional: Time Display")]
    [Tooltip("Current time of day (0 = midnight, 0.5 = noon, 1 = midnight)")]
    [Range(0f, 1f)]
    public float currentTimeOfDay = 0.5f;
    
    private Light directionalLight;
    private float rotationSpeed;
    
    void Start()
    {
        // Get the directional light component
        directionalLight = GetComponent<Light>();
        
        // Verify this is actually a directional light
        if (directionalLight.type != LightType.Directional)
        {
            Debug.LogWarning("DayNightCycle script should be attached to a Directional Light!");
        }
        
        // Calculate rotation speed (360 degrees per day duration)
        UpdateRotationSpeed();
        
        // Set initial rotation based on current time of day
        SetSunPosition(currentTimeOfDay);
    }
    
    void Update()
    {
        // Update rotation speed if day duration changed in inspector
        UpdateRotationSpeed();
        
        // Increment time based on rotation speed
        currentTimeOfDay += (rotationSpeed * Time.deltaTime) / 360f;
        
        // Keep time of day between 0 and 1
        if (currentTimeOfDay >= 1f)
        {
            currentTimeOfDay = 0f;
        }
        
        // Update sun position
        SetSunPosition(currentTimeOfDay);
    }
    
    private void UpdateRotationSpeed()
    {
        // Calculate degrees per second (360 degrees / day duration)
        rotationSpeed = 360f / dayDurationInSeconds;
    }
    
    private void SetSunPosition(float timeOfDay)
    {
        // Convert time of day to rotation angle
        // 0.0 = midnight (sun below horizon)
        // 0.5 = noon (sun at zenith)
        // 1.0 = midnight again
        
        float sunAngle = (timeOfDay * 360f) - 90f; // -90 to start at horizon at midnight
        
        // Apply rotation around X-axis to simulate sun movement across sky
        Vector3 sunRotation = new Vector3(sunAngle, noonRotation.y, noonRotation.z);
        transform.rotation = Quaternion.Euler(sunRotation);
        
        // Optional: Adjust light intensity based on sun height
        // Sun is brightest at noon (timeOfDay = 0.5) and dimmest at midnight
        float lightIntensity = Mathf.Clamp01(Mathf.Cos((timeOfDay * 2f - 1f) * Mathf.PI));
        directionalLight.intensity = lightIntensity;
        
        // Optional: Change light color based on time of day
        Color lightColor = GetSunColor(timeOfDay);
        directionalLight.color = lightColor;
    }
    
    private Color GetSunColor(float timeOfDay)
    {
        // Create color gradient for different times of day
        if (timeOfDay < 0.25f || timeOfDay > 0.75f) 
        {
            // Night time - dark blue
            return Color.Lerp(new Color(0.1f, 0.1f, 0.3f), Color.white, 
                             Mathf.Clamp01(Mathf.Cos((timeOfDay * 2f - 1f) * Mathf.PI)));
        }
        else if (timeOfDay < 0.3f || timeOfDay > 0.7f)
        {
            // Dawn/Dusk - orange/red
            return Color.Lerp(new Color(1f, 0.6f, 0.3f), Color.white, 
                             Mathf.Abs(timeOfDay - 0.5f) * 2f);
        }
        else
        {
            // Day time - white/yellow
            return Color.white;
        }
    }
    
    // Public method to set time of day from other scripts
    public void SetTimeOfDay(float time)
    {
        currentTimeOfDay = Mathf.Clamp01(time);
        SetSunPosition(currentTimeOfDay);
    }
    
    // Public method to get current time in hours (0-24)
    public float GetCurrentHour()
    {
        return currentTimeOfDay * 24f;
    }
}