using UnityEngine;

public class TouchTest : MonoBehaviour
{
    void Update()
    {
        if (Input.touchCount > 0)
        {
            Debug.Log("PHONE TOUCH DETECTED!");
        }
    }
}