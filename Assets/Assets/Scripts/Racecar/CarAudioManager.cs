
using UnityEngine;

public class CarAudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource Acceleration_Sound;
    [SerializeField] private AudioSource Deceleration_Sound;

    [Header("Speed Settings")]
    [SerializeField] private float Low_Speed_Threshold = 3f;

    private enum DrivingState
    {
        None,
        Accelerating,
        Decelerating
    }

    private DrivingState Current_State = DrivingState.None;

    private void Awake()
    {
        if (Acceleration_Sound == null || Deceleration_Sound == null)
        {
            Debug.LogError("CarAudioManager: AudioSources not assigned!", this);
            enabled = false;
            return;
        }

        Acceleration_Sound.loop = true;
        Deceleration_Sound.loop = true;

        StopSounds();
    }

    public void UpdateDrivingSounds(
        float currentSpeed,
        bool isAccelerating,
        bool isBraking)
    {
        DrivingState newState;

        // Braking takes priority
        if (isBraking && currentSpeed >= Low_Speed_Threshold)
        {
            newState = DrivingState.Decelerating;
        }
        // Acceleration works even from a standstill
        else if (isAccelerating)
        {
            newState = DrivingState.Accelerating;
        }
        // Releasing the accelerator plays deceleration audio
        else if (currentSpeed >= Low_Speed_Threshold)
        {
            newState = DrivingState.Decelerating;
        }
        else
        {
            newState = DrivingState.None;
        }

        ChangeState(newState);
    }

    private void ChangeState(DrivingState newState)
    {
        if (Current_State == newState)
            return;

        StopSounds();

        switch (newState)
        {
            case DrivingState.Accelerating:
                Acceleration_Sound.Play();
                break;

            case DrivingState.Decelerating:
                Deceleration_Sound.Play();
                break;
        }

        Current_State = newState;
    }

    private void StopSounds()
    {
        if (Acceleration_Sound != null)
            Acceleration_Sound.Stop();

        if (Deceleration_Sound != null)
            Deceleration_Sound.Stop();
    }

    private void OnDisable()
    {
        StopSounds();
        Current_State = DrivingState.None;
    }
}
