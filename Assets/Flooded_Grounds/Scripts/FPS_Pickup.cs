using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine;

public class FPS_Pickup : MonoBehaviour
{
    public float pickupDistance = 3f;
    public Transform rightHand;

    private Outline currentOutline;
    private Rigidbody heldObject;

    void Update()
    {
        DetectItem();

        if (Input.GetMouseButtonDown(1)) // Right-click
        {
            if (heldObject == null && currentOutline != null)
                PickUp(currentOutline.gameObject);
            else if (heldObject != null)
                Drop();
        }
    }

    void DetectItem()
    {
        // Remove outline if nothing is hit
        if (currentOutline != null)
            currentOutline.enabled = false;

        currentOutline = null;

        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, pickupDistance))
        {
            Outline outline = hit.collider.GetComponent<Outline>();

            if (outline != null)
            {
                outline.enabled = true;
                currentOutline = outline;
            }
        }
    }

    void PickUp(GameObject item)
    {
        heldObject = item.GetComponent<Rigidbody>();
        heldObject.useGravity = false;
        heldObject.isKinematic = true;

        heldObject.transform.SetParent(rightHand);
        heldObject.transform.localPosition = Vector3.zero;
        heldObject.transform.localRotation = Quaternion.identity;

        // Remove highlight when holding
        currentOutline.enabled = false;
        currentOutline = null;
    }

    void Drop()
    {
        heldObject.isKinematic = false;
        heldObject.useGravity = true;
        heldObject.transform.parent = null;

        heldObject = null;
    }
}

