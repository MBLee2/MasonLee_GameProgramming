using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestScript : MonoBehaviour
{
    //integer : int : whole numbers
    public int health = 9;
    //float : float : decimal
    public float speed = 4.4f;
    //string : string : list of characters
    public string myName = "John";
    //boolean : bool : true or false
    public bool wearsGlasses = false;

    Transform myTransform;
    GameObject myGameObject;

    //Vectors : hold multiple numbers
    Vector2 position; // x, y
    Vector3 velocity; // x, y, z

    Color color; // r, g, b, a --> 0-1 only

    // Start is called before the first frame update
    void Start()
    {
        string greeting = "hello";
        Debug.Log(greeting + " " + myName);

        position.x = 56.5f;

        color = new Color(0.5f, 0.5f, 0.5f, 1f);

        if( health == 0 )
        {
            Debug.Log("Game Over");
        } else if ( health < 3 )
        {
            Debug.Log("Low Health");
        } else
        {
            Debug.Log("fit as a fiddle");
        }

        if( wearsGlasses )
        {
            Debug.Log("Put on your glasses");
        }

        health = health + 1;
        health += 5;
        health++;
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("Updating...");
    }
}
