
using UnityEngine;
using UnityEngine.AI;


public class Area : MonoBehaviour
{
    public float Radius = 20;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;    
        Gizmos.DrawWireSphere(transform.position, Radius);
    }

    public Vector3 GetRandomPoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * Radius;
        randomDirection.y = 0;

        Vector3 randomPoint = transform.position + randomDirection;

        NavMeshHit hit;
        Vector3 finalPosition = transform.position;

        if (NavMesh.SamplePosition(randomPoint, out hit, 2f, 1))
        {
            finalPosition = hit.position;
        }

        return finalPosition;
    }
}

