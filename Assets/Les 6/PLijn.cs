using UnityEngine;

public class PLijn : MonoBehaviour
{
    [SerializeField] LineRenderer lR;
    
    public Vector3 supportVector = new Vector3(1,2,0);
    public Vector3 directionVector = new Vector3(1,1,0);
    Color lineColor = Color.white;

    float t = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lR.startColor = lineColor;
        lR.endColor = lineColor;
    }

    public void SetColor(Color c)
    {
        lR.startColor = c;
        lR.endColor = c;
    }

    // Update is called once per frame
    void Update()
    {
        lR.SetPosition(0,supportVector - 20 * directionVector);
        lR.SetPosition(1,supportVector + 20 * directionVector);
    }
}
