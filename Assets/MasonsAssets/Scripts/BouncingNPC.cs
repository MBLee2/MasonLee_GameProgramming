using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncingNPC : MonoBehaviour
{
    Rigidbody2D rBody;
    public Vector2 direction;
    public float speed = 3.0f;

    SpriteRenderer sRenderer;

    // Start is called before the first frame update
    void Start()
    {
        rBody = GetComponent<Rigidbody2D>();

        int randomNumber = Random.Range(0, 2);

        if(randomNumber == 0)
        {
            direction = Vector2.right;
        }

        if(randomNumber == 1)
        {
            direction = Vector2.up;
        }

        sRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (direction.x > 0)
        {
            sRenderer.flipX = true;
        }
        if (direction.x < 0)
        {
            sRenderer.flipX = false;
        }
    }

    private void FixedUpdate()
    {
        Vector2 newPosition = rBody.position + direction * speed * Time.fixedDeltaTime;

        rBody.MovePosition(newPosition);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        direction *= -1;

    }
}
