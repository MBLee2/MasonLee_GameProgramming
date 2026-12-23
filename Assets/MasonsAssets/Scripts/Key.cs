using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    Inventory playerInventory;

    bool isNearObject = false;

    private void Update()
    {
        if (isNearObject && Input.GetKeyDown(KeyCode.E))
        {
            playerInventory.keyCount++;
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            playerInventory = collision.gameObject.GetComponent<Inventory>();
            isNearObject = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        isNearObject = false;
    }
    
}
