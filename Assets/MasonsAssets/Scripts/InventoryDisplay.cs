using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryDisplay : MonoBehaviour
{
    public Text collectibleText;
    public Text keyText;
    public Inventory playerInventory;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        collectibleText.text = playerInventory.collectibleCount.ToString();
        keyText.text = playerInventory.keyCount.ToString();
    }
}
