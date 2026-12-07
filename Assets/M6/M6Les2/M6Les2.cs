using UnityEngine;

public class M6Les2 : MonoBehaviour
{
    Matrix3x3 M;
    [SerializeField] Transform[] Points;
    [SerializeField] pLine line;
    [SerializeField] GameObject ball;
    [SerializeField] GVector[] vectors;

    float minx, miny, maxx, maxy;
    Vector3 velocity = new Vector3(2,3,0);
    Vector3 normal, tangent;
    void Start()
    {
        minx = Basics.MinScreen().x;
        miny = Basics.MinScreen().y;
        maxy = Basics.MaxScreen().y;
        maxx = Basics.MaxScreen().x;
    }

    void Update()
    {
        line.supportVector = Points[0].position;
        line.directionVector = (Points[1].position - Points[0].position).normalized;
        M = new Matrix3x3(Points[0].position.x, Points[1].position.x, ball.transform.position.x,
            Points[0].position.y, Points[1].position.y, ball.transform.position.y, 1, 1, 1);
        //Debug.Log(M.Determinant());
        

        vectors[0].transform.position = ball.transform.position;
        vectors[1].transform.position = ball.transform.position;
        vectors[2].transform.position = ball.transform.position;

        vectors[0].vector = velocity * 0.3f;
        tangent = line.directionVector;
        normal = new Vector3(-tangent.y, tangent.x, 0);
        tangent = tangent * Vector3.Dot(velocity, tangent);
        vectors[1].vector = tangent * 0.3f;
        vectors[2].vector = normal * 0.3f;        
        normal = normal * Vector3.Dot(velocity, normal);

        

        ball.transform.position += velocity * Time.deltaTime;
        if(ball.transform.position.x < minx || ball.transform.position.x > maxx)
        {
            velocity.x = -velocity.x;
        }
        if (ball.transform.position.y < miny || ball.transform.position.y > maxy)
        {
            velocity.y = -velocity.y;
        }
        if(M.Determinant() >= 0)
        {
            velocity = tangent - normal;
            ball.transform.position += 2 * velocity * Time.deltaTime;
        }
    }
}
