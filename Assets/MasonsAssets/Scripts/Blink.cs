using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blink : MonoBehaviour
{
    // Start is called before the first frame update
    public SpriteRenderer circleRenderer;

    Color changeColor = Color.red;
    Color baseColor = Color.white;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.Space))
        {
            circleRenderer.color = changeColor;
        }
        else
        {
            circleRenderer.color = baseColor;
        }
    }
}
