using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonkeyController : MonoBehaviour
{
    public float MovementDirection;
    public float Speed = 7;
    float JumpStrength = 60f;

    public Rigidbody2D rb;

    Transform GroundCheck;
    LayerMask Ground;

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        MovementDirection = Input.GetAxis("Horizontal");

        if (Input.GetButtonDown("Jump") && CheckGround())
        {
            rb.AddForce(transform.up * JumpStrength, ForceMode2D.Impulse);
        }

    }

    public void FixedUpdate()
    {
        rb.velocity = new Vector2(MovementDirection * Speed, rb.velocity.y);
    }

    bool CheckGround()
    {
        if (Physics2D.OverlapCircle(GroundCheck.position, .25f, Ground))
        {
            return true;
        }
        return false;
    }

}