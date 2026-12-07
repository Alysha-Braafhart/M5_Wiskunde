using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

public class Les8 : MonoBehaviour
{
    Transform[] Points;
    PLijn[] Lines;
    GVector[] vectors;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        vectors[0].transform.position = Points[0].position;
        vectors[0].vector = Points[1].position - Points[0].position;

        Lines[0].supportVector = Points[0].position;
        Lines[0].directionVector = (Points[2].position - Points[0].position).normalized;

        Lines[1].supportVector = Points[0].position;
        Lines[1].directionVector = new Vector3 (-Lines[0].directionVector.y, Lines[0].directionVector.x, 0).normalized;

        vectors[1].vector = Lines[0].directionVector;
        vectors[2].vector = Lines[1].directionVector;

        vectors[1].vector = vectors[1].vector * Vector3.Dot(vectors[0].vector, vectors[1].vector);
        vectors[2].vector = vectors[2].vector * Vector3.Dot(vectors[0].vector, vectors[2].vector);
        
        vectors[1].transform.position = Points[0].position;
        vectors[2].transform.position = Points[0].position;
    }
}
