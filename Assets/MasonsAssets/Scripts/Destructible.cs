using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destructible : MonoBehaviour
{
    public int health = 3;
    public GameObject droppedItem;
    public bool doesDrop = true;

    public void DealDamage(int damageAmount)
    {
        health -= damageAmount;

        if(health <= 0)
        {
            if(doesDrop == true)
            {
                if(droppedItem != null)
                {
                    GameObject spawnedItem = Instantiate(droppedItem);
                    spawnedItem.transform.position = transform.position;
                }
            }

            Destroy(gameObject);
        }
    }
}
