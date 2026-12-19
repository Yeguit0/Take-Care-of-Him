using UnityEngine;
using UnityEngine.InputSystem;

public class Suika_PlayerController : MonoBehaviour
{
    public Vector2 direccion = new Vector2(1, 0);
    public float limite = 3;
    public Animator animator;
    private Vector2 moveInput;
    public Rigidbody2D rb;
    public float speed = 5f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x, -limite, limite);
        transform.position = position;
    }

    private void FixedUpdate()
    {
        Vector2 movement = moveInput * speed;
        rb.linearVelocity = movement;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
}
