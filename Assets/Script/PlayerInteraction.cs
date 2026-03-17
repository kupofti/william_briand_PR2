using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public int collectCount = 0;
    public HighScorePersistant pointage;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectable"))
        {
            other.gameObject.SetActive(false);
            collectCount++;

            pointage.OnChangerPointage(collectCount);
        }
    }
}
