using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Vector2 _moveInput;

    private void Update()
    {
        // Read input from keyboard (WASD / Arrows automatically handled)
        _moveInput = Keyboard.current != null
            ? new Vector2(
                (Keyboard.current.aKey.isPressed ? -1 : 0) + (Keyboard.current.dKey.isPressed ? 1 : 0),
                (Keyboard.current.sKey.isPressed ? -1 : 0) + (Keyboard.current.wKey.isPressed ? 1 : 0)
            )
            : Vector2.zero;

        if (_moveInput.magnitude > 0f)
        {
            Vector2 moveDir = _moveInput.normalized;
            transform.position += new Vector3(moveDir.x, moveDir.y, 0f) * (moveSpeed * Time.deltaTime);
        }
    }
}