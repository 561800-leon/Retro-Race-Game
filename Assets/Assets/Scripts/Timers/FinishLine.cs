
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class FinishLine : MonoBehaviour
{
    public RaceTimer raceTimer;

    private bool raceFinished = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !raceFinished)
        {
            raceFinished = true;

            raceTimer.StopTimer();

            Debug.Log("RACE FINISHED!");

            StartCoroutine(RestartRace());
        }
    }

    IEnumerator RestartRace()
    {
        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
