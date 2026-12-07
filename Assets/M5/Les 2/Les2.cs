using UnityEngine;

public class Les2 : MonoBehaviour
{
    [SerializeField] Triangle triangle;
    [SerializeField] Transform hAB;
    [SerializeField] Transform hBC;
    [SerializeField] Transform hCA;

    void Start()
    {
        
    }

    
    void Update()
    {
        hAB.position = triangle.A.position + 0.5f * (triangle.B.position - triangle.A.position);
        hBC.position = triangle.B.position + 0.5f * (triangle.C.position - triangle.B.position);
        hCA.position = triangle.C.position + 0.5f * (triangle.A.position - triangle.C.position);

    }
}
