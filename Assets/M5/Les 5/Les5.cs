using UnityEngine;
using UnityEngine.Rendering;

public class Les5 : MonoBehaviour
{
    [SerializeField] Transform A;
    [SerializeField] Transform B;
    [SerializeField] Transform C;
    [SerializeField] Transform D;

    [SerializeField] Transform intersectionPoint;

    [SerializeField] pLine line1;
    [SerializeField] pLine line2;

    void Start()
    {
        
    }

    
    void Update()
    {
        line1.supportVector = A.position;
        line1.directionVector = B.position - A.position;

        line2.supportVector = C.position;
        line2.directionVector = D.position - C.position;

        intersectionPoint.position = line1.intersectionPoint(line2);
    }
}
