using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneMenu : MonoBehaviour
{
    public Scene Menu;
    public GameObject[] Levels;
    private int index = 0;
    public void StartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void Back()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        Time.timeScale = 1;
    }
    public void NextLevel()
    {
        if (index >= 0 && index < Levels.Length-1)
        {
            Levels[index].transform.position -= new Vector3(2000, 0, 0);
            index++;
            Levels[index].transform.position -= new Vector3(2000, 0, 0);
        }
    }

    public void LastLevel()
    {
        if (index > 0 && index < Levels.Length)
        {
            Levels[index].transform.position += new Vector3(2000, 0, 0);
            index--;
            Levels[index].transform.position += new Vector3(2000, 0, 0);
        }
    }
    public void LevelChoise()
    {
        SceneManager.LoadScene("LevelChoise");
        Time.timeScale = 1;
    }

    public void Level()
    {
        SceneManager.LoadScene(Levels[index].name);
        Time.timeScale = 1;
    }
    public IEnumerator Pause()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(5f);
        Time.timeScale = 1f;
    }
}
