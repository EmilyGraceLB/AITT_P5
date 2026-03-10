using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;

public class Task5 : MonoBehaviour
{
    private bool grabbedSmth;
    GameObject thingBeingGrabbed;
    // Start is called before the first frame update
    void Start()
    {
        grabbedSmth = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (SteamVR_Input.GetStateDown("GrabPinch", SteamVR_Input_Sources.Any))
        {
            // attach other end of a spring component to an object
            SpringJoint joint = GetComponent<SpringJoint>();
            joint.connectedBody = thingBeingGrabbed.GetComponent<Rigidbody>();

        }

        if (SteamVR_Input.GetStateUp("GrabPinch", SteamVR_Input_Sources.Any))
        {
            grabbedSmth = false;
            SpringJoint joint = GetComponent<SpringJoint>();
            joint.connectedBody = null;

        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (grabbedSmth == false)
        {
            thingBeingGrabbed = other.gameObject;
            if (thingBeingGrabbed != null)
            {
                grabbedSmth = true;
            }
        }
    }

    //private void OnTriggerExit(Collider other)
    //{
    //    thingBeingGrabbed = null;
    //}
}
