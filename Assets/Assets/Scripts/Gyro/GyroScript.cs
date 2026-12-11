
using UnityEngine;

public class GyroScript : MonoBehaviour
{
    [Header("Gyroscope Settings")]
    public float MaxTiltAngle = 30f;
    public float SteeringSensitivity = 1f;
    public float Deadzone = 2f;
    public float SmoothSpeed = 8f;

    public float steeringInput { get; private set; }

    private Quaternion neutralRotation;
    private float targetSteering;
    private Gyroscope gyro;

    private void Start()
    {
        if (!SystemInfo.supportsGyroscope)
        {
            Debug.LogWarning("Gyroscope not supported!");
            return;
        }

        gyro = Input.gyro;
        gyro.enabled = true;

        Calibrate();
    }

    private void Update()
    {
        if (gyro == null || !gyro.enabled)
            return;

        Quaternion relativeRotation =
            Quaternion.Inverse(neutralRotation) * gyro.attitude;

        float tilt = Mathf.DeltaAngle(
            0f,
            relativeRotation.eulerAngles.z
        );

        if (Mathf.Abs(tilt) < Deadzone)
            tilt = 0f;

        targetSteering = Mathf.Clamp(
            -(tilt / MaxTiltAngle) * SteeringSensitivity,
            -1f,
            1f
        );

        steeringInput = Mathf.Lerp(
            steeringInput,
            targetSteering,
            Time.deltaTime * SmoothSpeed
        );

        Debug.Log("Steering: " + steeringInput);

    }

    public void Calibrate()
    {
        if (gyro == null)
            return;

        neutralRotation = gyro.attitude;

        steeringInput = 0f;
        targetSteering = 0f;
    }

    public void Recalibrate()
    {
        Calibrate();
    }
}
