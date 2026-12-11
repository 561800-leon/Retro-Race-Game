using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameLoad : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public void ButtonMethod()
    {
       // Object.FindFirstObjectByType<AudioManager>().Play("MenuButtonEffect");
        SceneManager.LoadScene("SampleScene");


    }
}