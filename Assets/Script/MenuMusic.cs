using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuMusic : MonoBehaviour
{
    public static MenuMusic instance = null;
    public AudioSource Music;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this; 
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        // Запускаем музыку, если это главная сцена или сцена выбора уровня
        if (SceneManager.GetActiveScene().buildIndex == 0 
            || SceneManager.GetActiveScene().buildIndex == 1)
        {
            Music.Play();
        }
    }

    private void Update()
    {
        // Проверяем текущую сцену и останавливаем музыку, если это уровень
        if (SceneManager.GetActiveScene().buildIndex > 1 && Music.isPlaying)
        {
            Music.Stop();
        }
        else if ((SceneManager.GetActiveScene().buildIndex == 0 || SceneManager.GetActiveScene().buildIndex == 1) && !Music.isPlaying)
        {
            Music.Play();
        }
    }
}
