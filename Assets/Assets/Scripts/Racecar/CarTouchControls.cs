
using UnityEngine;

public class CarTouchControls : MonoBehaviour
{
    public bool IsAccelerating { get; private set; }
    public bool IsBraking { get; private set; }

    public void AccelerateDown()
    {
        IsAccelerating = true;
    }

    public void AccelerateUp()
    {
        IsAccelerating = false;
    }

    public void BrakeDown()
    {
        IsBraking = true;
    }

    public void BrakeUp()
    {
        IsBraking = false;
    }
}
