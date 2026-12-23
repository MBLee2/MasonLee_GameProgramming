using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Inventory playerInventory = collision.gameObject.GetComponent<Inventory>();

            if(playerInventory.keyCount >= 1)
            {
                playerInventory.keyCount--;

                Destroy(gameObject);
            }
            
        }

    }
}
