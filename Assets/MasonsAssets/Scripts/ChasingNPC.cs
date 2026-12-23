using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChasingNPC : MonoBehaviour
{

    Rigidbody2D rBody;
    public Rigidbody2D playersRBody;
    public float speed = 2f;

    SpriteRenderer sRenderer;

    // Start is called before the first frame update
    void Start()
    {
        rBody = GetComponent<Rigidbody2D>();

        sRenderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        Vector2 direction;

        direction = (playersRBody.position - rBody.position).normalized;

        if (direction.x > 0)
        {
            sRenderer.flipX = true;
        }
        if (direction.x < 0)
        {
            sRenderer.flipX = false;
        }

        Vector2 newPos = rBody.position + direction * speed * Time.deltaTime;
        rBody.MovePosition(newPos);
    }
}
