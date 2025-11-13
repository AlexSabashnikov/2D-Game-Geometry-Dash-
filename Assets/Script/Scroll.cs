using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Scroll : MonoBehaviour
{
    private float speedWall = 100f; // Скорость движения
    private float speedFloor = 600f;
    public RectTransform[] floors; // Массив спрайтов пола
    public RectTransform[] walls;
    private float floorWidth;
    private float wallWidth;
    public List<Image> images;    // Ссылка на Image пола
    public float duration = 2f;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(ChangeColor());
        if (floors.Length > 0)
        {
            floorWidth = floors[0].rect.width;
        }
        if (walls.Length > 0)
        {
            wallWidth = walls[0].rect.width;
        }
    }

    // Update is called once per frame
    void Update()
    {        

        for(int i = 0; i < floors.Length; i++)
        {
            floors[i].anchoredPosition += Vector2.left * speedFloor * Time.deltaTime;

            // Проверяем, вышел ли пол за пределы экрана
            if (floors[i].anchoredPosition.x < -(3*floorWidth))
            {
                // Перемещаем пол вправо, чтобы создать эффект бесконечности
                Vector2 newPosition = floors[i].anchoredPosition;
                newPosition.x += (floorWidth * floors.Length)-80; // Перемещаем его вправо на ширину всех полов
                floors[i].anchoredPosition = newPosition;
            }
        }
        for (int i = 0; i < walls.Length; i++)
        {
            walls[i].anchoredPosition += Vector2.left * speedWall * Time.deltaTime;

            // Проверяем, вышел ли пол за пределы экрана
            if (walls[i].anchoredPosition.x < -wallWidth-20)
            {
                // Перемещаем пол вправо, чтобы создать эффект бесконечности
                Vector2 newPosition = walls[i].anchoredPosition;
                newPosition.x += (wallWidth * walls.Length)-20; // Перемещаем его вправо на ширину всех полов
                walls[i].anchoredPosition = newPosition;
            }
        }
    }

    private IEnumerator ChangeColor()
    {
        while (true) // Бесконечный цикл
        {
            Color targetColor = new Color(Random.value + 0.1f, Random.value + 0.1f, Random.value + 0.1f); // Случайный цвет
            yield return StartCoroutine(LerpColors(targetColor));
        }
    }

    private IEnumerator LerpColors(Color targetColor)
    {
        // Сохраняем начальные цвета всех изображений
        List<Color> initialColors = new List<Color>();
        foreach (Image img in images)
        {
            initialColors.Add(img.color);
        }

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            for (int i = 0; i < images.Count; i++)
            {
                // Линейная интерполяция цвета
                images[i].color = Color.Lerp(initialColors[i], targetColor, elapsedTime / duration);
            }
            elapsedTime += Time.deltaTime;
            yield return null; // Ждем до следующего кадра
        }

        // Устанавливаем конечный цвет для всех изображений
        foreach (Image img in images)
        {
            img.color = targetColor;
        }
    }
}
