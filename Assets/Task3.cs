using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;
using Valve.VR.InteractionSystem;

public class Task3 : MonoBehaviour
{
    // Start is called before the first frame update
    // set the game object that the script is on as the parent of another object
    GameObject thingBeingGrabbed;
    public GameObject hand;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // some code to get that game object...
  
        // check if the trigger is pressed
        if (SteamVR_Input.GetStateDown("GrabPinch", SteamVR_Input_Sources.Any))
        {
            thingBeingGrabbed.transform.parent = hand.transform;
            Rigidbody rb = thingBeingGrabbed.GetComponent<Rigidbody>();
            rb.isKinematic = true;
            
            //task 4
            Hand h = GetComponent<Hand>();
            Rigidbody toThrow = thingBeingGrabbed.GetComponent<Rigidbody>();
            toThrow.velocity = h.trackedObject.GetVelocity();
            toThrow.angularVelocity = h.trackedObject.GetAngularVelocity();

        } else
        {
            Rigidbody rb = thingBeingGrabbed.GetComponent<Rigidbody>();
            rb.isKinematic = false;
            thingBeingGrabbed.transform.parent = null;
            //thingBeingGrabbed = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        thingBeingGrabbed = other.gameObject;

    }

    private void OnTriggerExit(Collider other)
    {
        thingBeingGrabbed = null;
    }
}


