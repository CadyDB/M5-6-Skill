using UnityEngine;

public class M6Les4 : MonoBehaviour
{
    [SerializeField] Transform sun;
    [SerializeField] Transform earth;
    [SerializeField] Transform mars;
    [SerializeField] Transform venus;
    [SerializeField] Transform mercury;

    float angularVelocityEarth = -0.2f;
    float angleEarth = 0f;
    float REarth = 3f;

    float angularVelocityMars = -0.3f;
    float angleMars = 0f;
    float RMars = 4f;

    float angularVelocityVenus = -0.1f;
    float angleVenus = 0f;
    float RVenus = 2f;

    float angularVelocityMercury = -0.5f;
    float angleMercury = 0f;
    float RMercury = 1f;


    void Update()
    {
        earth.position = polarCoordinate(REarth, angleEarth);
        angleEarth += angularVelocityEarth * Time.deltaTime;

        mars.position = polarCoordinate(RMars, angleMars);
        angleMars += angularVelocityMars * Time.deltaTime;

        venus.position = polarCoordinate(RVenus, angleVenus);
        angleVenus += angularVelocityVenus * Time.deltaTime;

        mercury.position = polarCoordinate(RMercury, angleMercury);
        angleMercury += angularVelocityMercury * Time.deltaTime;
    }

    private Vector3 polarCoordinate(float R, float angle)
    {
        float x = R * Mathf.Cos(angle);
        float y = R * Mathf.Sin(angle);

        return new Vector3(x, y, 0);
    } 
}
