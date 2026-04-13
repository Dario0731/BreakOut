
using System;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [Header("Physics")]
    [SerializeField] Vector2 Velocity = new Vector2(1f, 3f);
    [SerializeField] float _collisionFloatMargin = 0.45f;
    [SerializeField] float maxBounceAngle = 75f;


    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // Visual   
    }

    void FixedUpdate() // Fisicas del juego -> 50 veces por segundo
    {
        rb.linearVelocity = Velocity;        
    }

    void OnHorizontalCollision()
    {
        Velocity = new Vector2(Velocity.x, Velocity.y * -1);
    }
    void OnVerticalCollision()
    {
        Velocity = new Vector2(Velocity.x * -1, Velocity.y);
    }

 void OnPaddleCollision(Collision2D collision)
{
    Transform paddleTransform = collision.transform;

    float paddleCenterX = paddleTransform.position.x;
    float ballCenterX = transform.position.x;

    Collider2D paddleCollider = collision.gameObject.GetComponent<Collider2D>();
    float halfWidth = paddleCollider.bounds.size.x / 2f;

    float offsetFromCenter = ballCenterX - paddleCenterX;

    float normalizedOffset = offsetFromCenter / halfWidth;
    normalizedOffset = Mathf.Clamp(normalizedOffset, -1f, 1f);

    float bounceAngle = normalizedOffset * maxBounceAngle;

    float speed = Velocity.magnitude;
    float angleInRadians = bounceAngle * Mathf.Deg2Rad;

    float newX = Mathf.Sin(angleInRadians) * speed;
    float newY = Mathf.Cos(angleInRadians) * speed;

    Velocity = new Vector2(newX, Mathf.Abs(newY));

    Debug.Log($"Paddle hit | ballX: {ballCenterX} | paddleX: {paddleCenterX} | offset: {normalizedOffset} | newVelocity: {Velocity}");
}

    void OnBlockCollision(Collision2D elementBlock)
    {
        Vector2 collision = elementBlock.GetContact(0).point;
        float xColPoint = collision.x - elementBlock.transform.position.x;
        float yColPoint = collision.y - elementBlock.transform.position.y;

        if (MathF.Abs(yColPoint) > _collisionFloatMargin)
        {
            OnHorizontalCollision();
        }
        else if (MathF.Abs(xColPoint) > _collisionFloatMargin)
        {
            OnVerticalCollision();
        }
    }

void OnCollisionEnter2D(Collision2D collision)
{
    Debug.Log($"Colisiona con objeto: {collision.gameObject.name} | tag: {collision.gameObject.tag}");
    
    string collisionTag = collision.gameObject.tag;

    if (collisionTag == Constants.HORIZONTAL_WALL_TAG)
    {
        OnHorizontalCollision();
    }

    if (collisionTag == Constants.VERTICAL_WALL_TAG)
    {
        OnVerticalCollision();
    }

    if (collisionTag == Constants.BLOCK_TAG)
    {
        OnBlockCollision(collision);
    }

    if (collisionTag == Constants.PADDLE_TAG)
    {
        OnPaddleCollision(collision);
    }
}
}
