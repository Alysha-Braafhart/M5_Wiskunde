using UnityEngine;

public class Les6 : MonoBehaviour
{
    [SerializeField] PLijn plijn;
    [SerializeField] Transform pointA;
    [SerializeField] Transform pointB;

    [SerializeField] GVector vector;
    Matrix2x2 R;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        plijn.supportVector = pointA.position;
        plijn.directionVector = pointB.position - pointA.position;
        vector.transform.position = pointB.position - pointA.position;
    }
}
