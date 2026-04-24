using UnityEngine;
using UnityEngine.InputSystem; // This tells Unity we are using the New System

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Awake()
    {
        // Find the Rigidbody2D on this object
        rb = GetComponent<Rigidbody2D>();
    }

    // This specific function is called automatically by the PlayerInput component
    // when you move the WASD keys or an Analog stick.
    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        // Smoothly apply the movement to the physics body
        rb.linearVelocity = moveInput * moveSpeed;
    }
}