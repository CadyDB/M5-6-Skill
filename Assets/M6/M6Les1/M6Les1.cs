using UnityEngine;

public class M6Les1 : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private MeshFilter meshFilter;

    Mesh mesh;
    Matrix3x3 matrix;

    void Start()
    {
        //matrix = new Matrix3x3();
        mesh = new Mesh();
        meshFilter.mesh = mesh;
    }

    
    void Update()
    {
        matrix = new Matrix3x3(points[0].position.x, points[1].position.x, points[2].position.x, points[0].position.y, points[1].position.y, points[2].position.y, 1,1,1);
        mesh.vertices = new Vector3[] { points[0].position, points[1].position, points[2].position };
        mesh.triangles = new int[] { 0, 1, 2 };
        mesh.RecalculateBounds();
        meshFilter.mesh = mesh;

        if(matrix.Determinant() < 0)
            meshRenderer.material.color = Color.green;
        else
            meshRenderer.material.color = Color.red;

        //Debug.Log("Determinant" + matrix.Determinant());
    }
}
