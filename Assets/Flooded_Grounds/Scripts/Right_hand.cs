using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FPSItemPickup : MonoBehaviour
{
    public float pickupDistance = 3f;
    public float throwForce = 10f;
    public Transform rightHand;

    private Rigidbody heldObject;
    private Vector3 originalLocalPos;
    private float swayAmount = 0.02f;
    private float swaySpeed = 6f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObject == null)
                TryPickup();
            else
                DropObject();
        }

        if (Input.GetMouseButtonDown(0) && heldObject != null)
        {
            ThrowObject();
        }

        if (heldObject != null)
        {
            ApplyHandSway();
        }
    }

    void TryPickup()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, pickupDistance))
        {
            if (hit.rigidbody)
            {
                heldObject = hit.rigidbody;
                heldObject.useGravity = false;
                heldObject.isKinematic = true;

                heldObject.transform.SetParent(rightHand);
                heldObject.transform.localPosition = Vector3.zero;
                heldObject.transform.localRotation = Quaternion.identity;

                originalLocalPos = heldObject.transform.localPosition;
            }
        }
    }

    void DropObject()
    {
        heldObject.useGravity = true;
        heldObject.isKinematic = false;
        heldObject.transform.parent = null;
        heldObject = null;
    }

    void ThrowObject()
    {
        heldObject.transform.parent = null;
        heldObject.isKinematic = false;
        heldObject.useGravity = true;

        heldObject.AddForce(transform.forward * throwForce, ForceMode.Impulse);
        heldObject = null;
    }

    void ApplyHandSway()
    {
        float swayX = Mathf.Sin(Time.time * swaySpeed) * swayAmount;
        float swayY = Mathf.Cos(Time.time * swaySpeed * 0.5f) * swayAmount;

        heldObject.transform.localPosition = originalLocalPos + new Vector3(swayX, swayY, 0);
    }
}
