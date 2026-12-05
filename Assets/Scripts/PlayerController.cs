using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float jumpForce;
    public float lifingForce;

    public bool jumped;
    public bool doubleJumped;

    public LayerMask whatIsGround;

    private Rigidbody2D rb;
    private float timestamp;
    private BoxCollider2D collider;

    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        collider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        if (!GameManager.instance.inGame) return;
        if (IsGrounded() && Time.time >= timestamp)
        {
            if (jumped || doubleJumped)
            {
                jumped = false;
                doubleJumped = false;
            }
            timestamp = Time.time + 1f;
        }

        if (Input.GetMouseButton(0))
        {
            if (!jumped)
            {
                rb.velocity = new Vector2(0f, jumpForce);
                jumped = true;
            }
            else if (!doubleJumped)
            {
                rb.velocity = new Vector2(0f, jumpForce);
                doubleJumped = true;
            }
        }

        if (Input.GetMouseButtonDown(0) && rb.velocity.y <= 0)
        {
            rb.AddForce(new Vector2(0f, lifingForce * Time.deltaTime));
        }
    }

    private bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            collider.bounds.center,
            collider.bounds.size,
            0f,
            Vector2.down,
            0.1f,
            whatIsGround
        );
        return hit.collider != null;
    }

    void PlayerDeath()
    {
        GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
        GameManager.instance.GameOver();
    }  

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            PlayerDeath();
        }
    }
}
