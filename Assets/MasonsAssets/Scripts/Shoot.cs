using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    public GameObject prefabToShoot;

    Vector2 cursorPos;
    Vector2 playerPos;

    Vector2 aim = Vector2.right;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        /*if(Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0)
        {
            aim.x = Input.GetAxisRaw("Horizontal");
            aim.y = Input.GetAxisRaw("Vertical");
        }*/

        cursorPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        playerPos = transform.position;

        aim = cursorPos - playerPos;

        if (Input.GetButtonDown("Fire1")) 
        {
            ShootProjectile();
        }
    }

    void ShootProjectile()
    {
        GameObject shotObject = Instantiate(prefabToShoot);
        shotObject.transform.position = transform.position;

        Projectile projectileComponent = shotObject.GetComponent<Projectile>();
        projectileComponent.direction = aim.normalized;
    }
}
