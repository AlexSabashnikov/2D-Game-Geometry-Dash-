using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Assets.Script;
using Unity.VisualScripting;
using UnityEngine;
public class LevelCreate : MonoBehaviour
{
    public GameObject spikePrefab;
    public GameObject gspikePrefab;
    public GameObject minispikePrefab;
    public GameObject minigspikePrefab;
    public GameObject cubePrefab;
    public GameObject gcubePrefab;
    public GameObject portalyPrefab;
    public GameObject portalbPrefab;
    public GameObject portalballPrefab;
    public GameObject portalcubePrefab;
    public GameObject portalufoPrefab;
    public GameObject portalshipPrefab;
    public GameObject sphereyPrefab;
    public GameObject floorPrefab;
    public GameObject unvisiblePrefab;
    public GameObject portalacPrefab;
    public GameObject finishStar;
    public string level;

    void Start()
    {
        TypeXY typeXY = new TypeXY();
        TextAsset levelData = Resources.Load<TextAsset>(level);
        ObstacleData[] obstacles = typeXY.LoadObstacles(levelData);

        foreach (var obstacle in obstacles)
        {
            Vector3 position = new Vector3(obstacle.X, obstacle.Y, 0);
            Quaternion rotate = new Quaternion(0, 0, obstacle.R, obstacle.R);
            LoadObstacles(obstacle.Type, position, rotate);
        }
    }

    void LoadObstacles(string type, Vector3 position, Quaternion rotate)
    {
        switch (type)
        {
            case "gspike":
                Instantiate(spikePrefab, position, Quaternion.identity);
                break;
            case "cube":
                Instantiate(cubePrefab, position, Quaternion.identity);
                break;
            case "gcube":
                Instantiate(gcubePrefab, position, Quaternion.identity);
                break;
            case "spike":
                Instantiate(gspikePrefab, position, rotate);
                break;
            case "minispike":
                position.y -= 0.3f;
                Instantiate(minispikePrefab, position, Quaternion.identity);
                break;
            case "minigspike":
                position.y += 0.3f;
                Instantiate(minigspikePrefab, position, Quaternion.identity);
                break;
            case "portaly":
                Instantiate(portalyPrefab, position, rotate);
                break;
            case "portalb":
                Instantiate(portalbPrefab, position, rotate);
                break;
            case "portalball":
                Instantiate(portalballPrefab, position, rotate);
                break;
            case "portalcube":
                Instantiate(portalcubePrefab, position, rotate);
                break;
            case "portalufo":
                Instantiate(portalufoPrefab, position, rotate);
                break;
            case "portalship":
                Instantiate(portalshipPrefab, position, rotate);
                break;
            case "spherey":
                Instantiate(sphereyPrefab, position, Quaternion.identity);
                break;
            case "floor":
                Instantiate(floorPrefab, position, rotate);
                break;
            case "unvisible":
                Instantiate(unvisiblePrefab, position, Quaternion.identity);
                break;
            case "portalac":
                Instantiate(portalacPrefab, position, rotate);
                break;
            case "finishstar":
                Instantiate(finishStar, position, Quaternion.identity);
                break;
            default:
                Debug.LogWarning("Unknown type: " + type);
                break;
        }
    }
}
