using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerLight : GenericTrigger
{
    public GameObject lightObject;

    public override void triggerOn()
    {
        setLightState(true);
    }

    public override void triggerOff()
    {
        setLightState(false);
    }

    void setLightState(bool active)
    {
        lightObject.SetActive(active);
    }
}
