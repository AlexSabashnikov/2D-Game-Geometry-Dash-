using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad : MonoBehaviour
{
    public void ReloadScene()
    {
        string current = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(current);
        RestartLevel();
    }

    public void Pause()
    {
        Time.timeScale = 0f;
    }

    public void PauseEnd()
    {
        Time.timeScale = 1f;
    }
    private void RestartLevel()
    {
        Time.timeScale = 1f; // ¬осстановить нормальную скорость времени
    }
}
