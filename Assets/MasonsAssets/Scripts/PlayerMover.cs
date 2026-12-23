using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    public Rigidbody2D rBody;

    public Vector2 inputDirection; //(x,y)

    Vector2 cursorPos;
    Vector2 dirToCursor;

    float speed = 3.0f;
    public int stamina = 100;

    SpriteRenderer sRenderer;

    // Start is called before the first frame update
    void Start()
    {
        sRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift) && stamina > 0)
        {
            speed = 4.5f;
        }
        else
        {
            speed = 3.0f;
        }

        inputDirection.x = Input.GetAxis("Horizontal");
        inputDirection.y = Input.GetAxis("Vertical");

        cursorPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        dirToCursor = cursorPos - rBody.position;
        

        if(dirToCursor.x > 0)
        {
            sRenderer.flipX = false;
        }
        if(dirToCursor.x < 0)
        {
            sRenderer.flipX = true;
        }

    }

    private void FixedUpdate()
    {
        if(inputDirection.x > 0 || inputDirection.y > 0)
        {
            if(speed == 4.5)
            {
                stamina -= 2;
            }
        }
        else
        {
            if(stamina < 100)
            {
                stamina++;
            }
        }

        Vector2 newPosition = rBody.position + inputDirection * speed * Time.fixedDeltaTime;

        rBody.MovePosition(newPosition);
    }
}
