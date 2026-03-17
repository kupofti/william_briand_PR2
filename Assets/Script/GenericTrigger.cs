using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenericTrigger : MonoBehaviour
{
    public string targetTag = "Player";

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag))
        {
            Debug.Log("boop");
            triggerOn();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(targetTag))
        {
            triggerOff();
        }
    }

    public virtual void triggerOn()
    {
        
    }

    public virtual void triggerOff()
    {
        
    }
}
