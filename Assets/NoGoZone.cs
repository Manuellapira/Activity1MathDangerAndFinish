using UnityEngine;
using UnityEngine.SceneManagement;

public class NoGoZone : MonoBehaviour
{
    public Transform player;
    public float warningDistance = 3f;
    public float dangerDistance = 1.5f;
    public float shakeAmount = 0.1f;

    private Vector3 _originalPos;
    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;

    private void Start()
    {
        _originalPos = transform.position;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_spriteRenderer != null)
        {
            _originalColor = _spriteRenderer.color;
        }
    }

    private void Update()
    {
        if (player == null || _spriteRenderer == null) return;

        // 2D distance (X/Y only)
        float dx = player.position.x - transform.position.x;
        float dy = player.position.y - transform.position.y;
        float distance = Mathf.Sqrt(dx * dx + dy * dy);

        if (distance < warningDistance)
        {
            // Shake + red
            transform.position = _originalPos + new Vector3(
                Random.Range(-shakeAmount, shakeAmount),
                Random.Range(-shakeAmount, shakeAmount),
                0f
            );
            _spriteRenderer.color = Color.red;
        }
        else
        {
            // Reset
            transform.position = _originalPos;
            _spriteRenderer.color = _originalColor;
        }

        if (distance < dangerDistance)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}