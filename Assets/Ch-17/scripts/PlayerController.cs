using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Dit zijn twee variabelen
    // MoveSpeed bepaalt de snelheid van de speler
    // JumpForce bepaalt de kracht waarmee de speler springt
    // canDoubleJump bestaat, zodat de speler een dubbele sprong kan maken
    // RunSpeed is de snelheid van de speler wanneer hij rent
    public float moveSpeed = 5f;
    public float runSpeed = 9f;
    public float jumpForce = 5f;
    private bool isGrounded;
    private bool canDoubleJump;
    private Rigidbody2D rb;

    // Start initialiseerd de Rigidbody2D component van de speler
    //Dit houd in dat hij de Rigidbody2D component van de speler ophaalt en opslaat in de variabele rb
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // behandelt de horizontale beweging van de speler
        float moveInput = Input.GetAxis("Horizontal");
        float currentSpeed = Input.GetKey(KeyCode.E) ? runSpeed : moveSpeed;
        rb.linearVelocity = new Vector2(moveInput * currentSpeed, rb.linearVelocity.y);

        // behandelt het springen van de speler
        if (Input.GetButtonDown("Jump") && (isGrounded || canDoubleJump))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            canDoubleJump = isGrounded; // True on first jump, false on second jump
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check of the speler de grond raakt
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        // Check of de speler de grond verlaat
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
