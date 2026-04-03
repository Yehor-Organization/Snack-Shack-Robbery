using UnityEngine;
using UnityEngine.AI;

public class Area : MonoBehaviour
{
    public enum AreaShape
    {
        Sphere,
        Cube
    }

    public AreaShape shape = AreaShape.Sphere;

    public float Radius = 20f;
    public Vector3 CubeSize = new Vector3(20f, 20f, 20f);

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;

        if (shape == AreaShape.Sphere)
        {
            Gizmos.DrawWireSphere(transform.position, Radius);
        }
        else if (shape == AreaShape.Cube)
        {
            Gizmos.DrawWireCube(transform.position, CubeSize);
        }
    }

    public Vector3 GetRandomPoint()
    {
        Vector3 randomPoint = transform.position;

        if (shape == AreaShape.Sphere)
        {
            Vector3 randomDirection = Random.insideUnitSphere * Radius;
            randomDirection.y = 0;
            randomPoint += randomDirection;
        }
        else if (shape == AreaShape.Cube)
        {
            float x = Random.Range(-CubeSize.x / 2, CubeSize.x / 2);
            float z = Random.Range(-CubeSize.z / 2, CubeSize.z / 2);
            randomPoint += new Vector3(x, 0, z);
        }

        NavMeshHit hit;
        Vector3 finalPosition = transform.position;

        if (NavMesh.SamplePosition(randomPoint, out hit, 2f, NavMesh.AllAreas))
        {
            finalPosition = hit.position;
        }

        return finalPosition;
    }
}