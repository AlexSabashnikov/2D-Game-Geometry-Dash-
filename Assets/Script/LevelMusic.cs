using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LevelMusic : MonoBehaviour
{
    [SerializeField] AudioSource BackgroundMusic;
    private float duration = 5f;
    private float start;
    public GameObject Finish;
    public GameObject PauseIm;
    public GameObject End;

    // Update is called once per frame
    void Update()
    {
        if (End.activeInHierarchy)
        {
            start = BackgroundMusic.volume;
            StartCoroutine(StartFade(start));
        }

        if (PauseIm.activeInHierarchy)
        {
            BackgroundMusic.Pause();
        }
        else
        {
            BackgroundMusic.UnPause(); // Возобновляем музыку, если пауза не активна
        }

        if (Finish.activeInHierarchy)
        {
            BackgroundMusic.enabled = false;
        }
        else
        {
            BackgroundMusic.enabled = true;
        }
    }
    public IEnumerator StartFade(float start)
    {
        float currentTime = 0;
        while (currentTime < duration)
        {
            BackgroundMusic.volume = Mathf.Lerp(start, 0, currentTime / duration);         
            currentTime += Time.deltaTime;
            yield return null;
        }
        BackgroundMusic.volume = 0; // Убедимся, что громкость точно равна 0
        BackgroundMusic.Stop();
        Time.timeScale = 0;
    }
}
