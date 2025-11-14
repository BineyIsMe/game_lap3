using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickableItem : MonoBehaviour
{
    public Transform playerHand;

    Rigidbody rb;
    Collider col;
    bool isHeld = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    void Update()
    {
        // If holding the item -> right click to throw
        if (isHeld && Input.GetMouseButtonDown(1))
        {
            Throw();
        }
    }

    void OnMouseDown()
    {
        // Only pick up if not already held
        if (!isHeld)
            PickUp();
    }

    void PickUp()
    {
        isHeld = true;

        rb.isKinematic = true;
        rb.useGravity = false;
        col.enabled = false;

        transform.SetParent(playerHand);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    void Throw()
    {
        isHeld = false;

        transform.SetParent(null);

        rb.isKinematic = false;
        rb.useGravity = true;
        col.enabled = true;

        // Add forward throw force
        rb.AddForce(Camera.main.transform.forward * 8f, ForceMode.Impulse);

    }
}
