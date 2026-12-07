using UnityEngine;

public class MoonAndEarth : MonoBehaviour
{
    [SerializeField] Transform earth;
    [SerializeField] Transform moon;

    float angularVelocityMoon = 0.5f;
    float angleMoon = 0f;
    float RMoon = 0.5f;

    void Start()
    {
        
    }

   
    void Update()
    {
        moon.position = earth.position + polarCoordinate(RMoon, angleMoon);
        angleMoon += angularVelocityMoon * Time.deltaTime;
    }
    private Vector3 polarCoordinate(float R, float angle)
    {
        float x = R * Mathf.Cos(angle);
        float y = R * Mathf.Sin(angle);

        return new Vector3(x, y, 0);
    }
}
