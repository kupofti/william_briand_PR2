using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerAnim : GenericTrigger
{
    public Animator lightAnimator;

    public override void triggerOn()
    {
        lightAnimator.Play("SpotsFadeIn");
    }

    public override void triggerOff()
    {
        lightAnimator.Play("SpotsFadeOut");
    }
}
