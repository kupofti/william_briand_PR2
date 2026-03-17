using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class TriggerVideo : GenericTrigger
{
    public VideoPlayer videoPlayer;

    public override void triggerOn()
    {
        videoPlayer.Play();
    }

    public override void triggerOff()
    {
        videoPlayer.Stop();
    }
}
