using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Script
{
    [System.Serializable]
    public struct ObstacleData
    {
        public string Type;
        public float X;
        public float Y;
        public float R;

        public ObstacleData(string type, float x, float y, float r)
        {
            Type = type;
            X = x;
            Y = y;
            R = r;
        }
    }
    public class TypeXY
    {
        private List<ObstacleData> obstacles;

        public TypeXY()
        {
            obstacles = new List<ObstacleData>();
        }

        public ObstacleData ObstacleData
        {
            get => default;
            set
            {
            }
        }

        public ObstacleData[] LoadObstacles(TextAsset levelData)
        {
            //Чтение из файла объектов уровня и их расположение
            if (levelData != null)
            {
                string[] lines = levelData.text.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < lines.Length; i++)
                {
                    string[] values = lines[i].Split(',');

                    if (values.Length < 3)
                    {
                        Debug.LogError("Not enough values in line: " + lines[i]);
                        continue; // Пропустить эту итерацию
                    }

                    string type = values[0].Trim();
                    string s;
                    string g;
                    string t;
                    float y = 0;
                    float x = 0;
                    float r = 0;

                    try
                    {
                        s = Convert.ToString(values[1]);
                        g = Convert.ToString(values[2]);
                        x = Convert.ToSingle(s);
                        y = Convert.ToSingle(g);
                        if(values.Length == 4)
                        {
                            t = Convert.ToString(values[3]);
                            r = Convert.ToSingle(t);
                        }
                    }
                    catch (FormatException e)
                    {
                        Debug.LogError($"Failed to parse float from values: {values[1]}, {values[2]} - Error: {e.Message}");
                        continue;
                    }

                    obstacles.Add(new ObstacleData(type, x, y, r));
                }
            }

            return obstacles.ToArray();
        }
    }
}
