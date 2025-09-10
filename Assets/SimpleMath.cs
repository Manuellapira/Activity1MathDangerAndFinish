using UnityEngine;

public class SimpleMath : MonoBehaviour
{
    public Transform target;

    private void Update()
    {
        if (target != null)
        {
            // Manual 3D distance calculation
            float distance = Mathf.Sqrt(
                Mathf.Pow(target.position.x - transform.position.x, 2) +
                Mathf.Pow(target.position.y - transform.position.y, 2) +
                Mathf.Pow(target.position.z - transform.position.z, 2)
            );

            // Unity built-in method
            float vectorDist = Vector3.Distance(target.position, transform.position);

            Debug.Log($"Manual Distance: {distance}, Vector3.Distance: {vectorDist}");
        }
    }
}