using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsObject : MonoBehaviour
{
    public float forceStrength = 10f;     // you can change this in inspector
    public float torqueStrength = 10f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Movement forces
        if (Input.GetKey(KeyCode.W))
            rb.AddForce(Vector3.forward * forceStrength);

        if (Input.GetKey(KeyCode.S))
            rb.AddForce(Vector3.back * forceStrength);

        if (Input.GetKey(KeyCode.A))
            rb.AddForce(Vector3.left * forceStrength);

        if (Input.GetKey(KeyCode.D))
            rb.AddForce(Vector3.right * forceStrength);

        // Spin the object using torque
        if (Input.GetKey(KeyCode.Space))
            rb.AddTorque(Vector3.up * torqueStrength);
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Hit something: " + collision.gameObject.name);
    }
}

