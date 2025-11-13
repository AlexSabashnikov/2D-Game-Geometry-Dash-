using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Script
{
    public class Floor : MonoBehaviour
    {
        public Transform wall;
        public Transform player;
        private GameMode mainPlayer;
        private Platform platform;
        private float currentPlayerDistance;
        public GameObject[] floors; // Массив спрайтов Floors
        private int currentFloorIndex = 0; // Индекс текущего спрайта
        void Start()
        {
            mainPlayer = new GameMode();
            platform = new Platform();
            currentPlayerDistance = mainPlayer.PlayerDistance + 40;
        }

        // Update is called once per frame
        void Update()
        {
            if ((player.position.x - currentPlayerDistance) >= mainPlayer.PlayerDistance)
            {
                mainPlayer.Dist();
            }
            if (mainPlayer.IsDistanceComplete)
            {
                Transportade();
            }
        }

        public void Transportade()
        {
            currentPlayerDistance = player.position.x;
            mainPlayer.IsDistanceComplete = false;

            // Перемещаем текущий спрайт
            MoveCurrentFloor();

            // Переходим к следующему спрайту
            if (currentFloorIndex < floors.Length && currentFloorIndex >= 0)
            {
                currentFloorIndex = (currentFloorIndex + 1) % floors.Length;
            }
        }

        private void MoveCurrentFloor()
        {
            // Получаем текущий спрайт
            GameObject currentFloor = floors[currentFloorIndex];
            // Перемещаем спрайт на значение Transport
            currentFloor.transform.position += new Vector3(platform.Transport, 0, 0);
        }
    }
}
