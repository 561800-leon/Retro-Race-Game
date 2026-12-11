
using UnityEngine;

public class StartLine : MonoBehaviour
{
    public RaceTimer raceTimer;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            raceTimer.StartTimer();
        }
    }
}
