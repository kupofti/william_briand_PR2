using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndScreen : MonoBehaviour
{
    public void show()
    {
        Cursor.lockState = CursorLockMode.None;
        gameObject.SetActive(true);
    }

    public void quit()
    {
        Application.Quit();
    }
}
