using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovements : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("space"))
        {
            // We want the player to jump, so to jump we have to move upward that is in y direction
            GetComponent<Rigidbody>().linearVelocity = new Vector3(0, 5, 0);

        }
        if (Input.GetKey("up"))
        {
            GetComponent<Rigidbody>().linearVelocity = new Vector3(0, 0, -3);
        }
        if (Input.GetKey("down"))
        {
            GetComponent<Rigidbody>().linearVelocity = new Vector3(0, 0, 3);
        }
        if (Input.GetKey("left"))
        {
            GetComponent<Rigidbody>().linearVelocity = new Vector3(3, 0, 0);
        }
        if (Input.GetKey("right"))
        {
            GetComponent<Rigidbody>().linearVelocity = new Vector3(-3, 0, 0);
        }
    }
}
