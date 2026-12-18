using UnityEngine;
using UnityEngine.InputSystem;

public class Out_PlayerController : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = 5f;
    public bool canMove = true;
    public bool isDead = false;

    public Vector2 direccion = new Vector2(1, 0);
    public Animator animator;
    private Vector2 moveInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetFloat("X", rb.linearVelocity.x);
        animator.SetFloat("Y", rb.linearVelocity.y);

        if (!canMove)
        {
            speed = 0;
        }
    }

    private void FixedUpdate()
    {
        Vector2 movement = moveInput * speed;
        rb.linearVelocity = movement;

        if (rb.linearVelocity.x > 0.1f)
        {
            direccion = Vector2.right;
        }
        else if (rb.linearVelocity.x < -0.1f)
        {
            direccion = Vector2.left;
        }
        else if (rb.linearVelocity.y > 0.1f)
        {
            direccion = Vector2.up;
        }
        else if (rb.linearVelocity.y < -0.1f)
        {
            direccion = Vector2.down;
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (canMove)
        {
            moveInput = context.ReadValue<Vector2>();
        }
    }
}
