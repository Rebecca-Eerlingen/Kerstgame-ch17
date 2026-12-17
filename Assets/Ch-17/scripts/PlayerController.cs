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
    // animator is de Animator component van de speler, om animaties af te spelen
    public float moveSpeed = 5f;
    public float runSpeed = 9f;
    public float jumpForce = 5f;
    private bool isGrounded;
    private bool canDoubleJump;
    private Rigidbody2D rb;
    private Animator animator;


    // GetComponent haalt de componenten van het object op, dit word in een variabele opgeslagen.
    // In dit geval de Rigidbody2D en Animator componenten.
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

    }

    //Dit maakt gebruik van de raycasting methode om te controleren of de speler op de grond staat.
    //Raycasting gebruikt een straal die vanaf een specifiek punt om te kijken of hij iets raakt.
    //In dit geval wordt de staal naar beneden gericht om te kijken of de speler de grond raakt.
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
            canDoubleJump = isGrounded; // True bij de eerste jump, false bij de tweede jump
        }

        // Update de animator parameters, zodat de juiste animaties worden afgespeeld
        animator.SetFloat("Speed", Mathf.Abs(moveInput));
        animator.SetBool("IsGrounded", isGrounded);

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
