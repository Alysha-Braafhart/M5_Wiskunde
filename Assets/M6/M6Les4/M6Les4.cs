using UnityEngine;

public class M6Les4 : MonoBehaviour
{
    [SerializeField] Transform sun;
    [SerializeField] Transform earth;
    [SerializeField] Transform moon;
    [SerializeField] Transform mars;
    [SerializeField] Transform venus;
    [SerializeField] Transform mercurius;
    [SerializeField] Transform jupiter;
    [SerializeField] Transform saturn;
    [SerializeField] Transform uranus;
    [SerializeField] Transform neptune;


    float anglervelocityEarth = 1f;
    float angleEarth = 0;

    float anglervelocityMoon = 1f;
    float angleMoon = 0;

    float anglervelocityVenus = 0.75f;
    float angleVenus = 0;

    float anglervelocityMars = 0.5f;
    float angleMars = 0;

    float anglervelocityMercurius = 2.5f;
    float angleMercurius = 0f;

    float anglervelocityJupiter = 0.1f;
    float angleJupiter = 0f;

    float anglervelocitySaturn = 0.05f;
    float angleSaturn = 0f;

    float anglervelocityUranus = 0.02f;
    float angleUranus = 0f;

    float anglervelocityNeptune = 0.01f;
    float angleNeptune = 0f;

    [SerializeField] float sunSpeed = 4f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        sun.position -= new Vector3(1f, 0, 0)* sunSpeed * Time.deltaTime;

        earth.position = sun.position + Cordinates(2, angleEarth);
        angleEarth -= anglervelocityEarth * Time.deltaTime;

        moon.position = earth.position + Cordinates(1, angleMoon);
        angleMoon -= anglervelocityMoon * Time.deltaTime;

        mars.position = sun.position + Cordinates(3, angleMars);
        angleMars -= anglervelocityMars * Time.deltaTime;

        venus.position = sun.position + Cordinates(1.5f, angleVenus);
        angleVenus -= anglervelocityVenus * Time.deltaTime;

        mercurius.position = sun.position + Cordinates(0.5f, angleMercurius);
        angleMercurius -= anglervelocityMercurius * Time.deltaTime;

        jupiter.position = sun.position + Cordinates(5, angleJupiter);
        angleJupiter -= anglervelocityJupiter * Time.deltaTime;

        saturn.position = sun.position + Cordinates(6, angleSaturn);
        angleSaturn -= anglervelocitySaturn * Time.deltaTime;

        uranus.position = sun.position + Cordinates(7, angleUranus);
        angleUranus -= anglervelocityUranus * Time.deltaTime;

        neptune.position = sun.position + Cordinates(8, angleNeptune);
        angleNeptune -= anglervelocityNeptune * Time.deltaTime;
    }

    private Vector3 Cordinates(float R, float angle)
    {
        float x = R * Mathf.Cos(angle);
        float y = R * Mathf.Sin(angle);
        return new Vector3(x, y, 0);
    }
}

        // angleSun -= anglervelocitySun * Time.deltaTime;
        // sun.position = Cordinates(0, angleSun);