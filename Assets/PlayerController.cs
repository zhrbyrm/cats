using UnityEngine;
using Unity.Netcode;

public class PlayerController : NetworkBehaviour
{
    public float moveSpeed = 5f;
    public SimpleJoystick joystick;

    void Start()
    {
        if (joystick == null)
        {
            joystick = FindObjectOfType<SimpleJoystick>();
        }
    }

    void Update()
    {
        if (!IsOwner) return;

        float h = 0f;
        float v = 0f;

        if (joystick != null)
        {
            h = joystick.InputDirection.x;
            v = joystick.InputDirection.y;
        }

        float kh = Input.GetAxis("Horizontal");
        float kv = Input.GetAxis("Vertical");

        if (Mathf.Abs(kh) > 0.1f) h = kh;
        if (Mathf.Abs(kv) > 0.1f) v = kv;

        Vector3 direction = new Vector3(h, 0, v);

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.position += direction * moveSpeed * Time.deltaTime;
            transform.forward = direction;
        }
    }
}
