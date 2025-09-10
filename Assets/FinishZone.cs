using UnityEngine;

public class FinishZone : MonoBehaviour
{
    public Transform player;
    public GameObject winUI;
    public float winDistance = 1.5f;

    private void Start()
    {
        winUI.SetActive(false);
    }

    private void Update()
    {
        if (player == null) return;

        float dx = player.position.x - transform.position.x;
        float dz = player.position.z - transform.position.z;

        float distance = Mathf.Sqrt(dx * dx + dz * dz);

        if (distance < winDistance)
        {
            winUI.SetActive(true);
            Time.timeScale = 0f; // pause game
        }
    }
}