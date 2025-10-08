using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{

    Rigidbody 2D rbody;

    // Start is called before the first frame update
    void Awake()
    {
        rbody = GetComponent<Rigidbody2D>();       
    }

    // Update is called once per frame
    public void Launch(Vector2 direction, float force)
    {
        rbody.AddForce(direction * force);    
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(GameObject);
    }
}
