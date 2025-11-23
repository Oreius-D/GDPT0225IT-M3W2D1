using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f;// velocità di movimento
    public float jumpForce = 7f;
    public int playerNumber;

    private Rigidbody2D rb;// riferimento al Rigidbody2D
    private Vector2 input;// input da tastiera
    private bool isJumping = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (playerNumber == 1)
        {
            // Prendo l’input da tastiera
            float moveX = Input.GetAxis("P1Horizontal");   // A/D o Frecce sinistra/destra
            input = new Vector2(moveX, 0f);

            // Input salto
            if (Input.GetButtonDown("P1Jump") && !isJumping)
            {
                isJumping = true;
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
        }
        else if (playerNumber == 2) 
        {
            // Prendo l’input da tastiera
            float moveX = Input.GetAxis("P2Horizontal");   // A/D o Frecce sinistra/destra
            input = new Vector2(moveX, 0f);

            // Input salto
            if (Input.GetButtonDown("P2Jump") && !isJumping)
            {
                isJumping = true;
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
        }

    }

    void FixedUpdate()
    {
        // Movimento orizzontale
        rb.velocity = new Vector2(input.x * speed, rb.velocity.y);
    }

    // Controllo su cui sei
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Sei tornato a terra? (su layer Ground ad esempio)
        if (collision.collider.CompareTag("Ground"))
        {
            isJumping = false;
        }
    }

}
