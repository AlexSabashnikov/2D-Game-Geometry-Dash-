using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wall : MonoBehaviour
{
    public GameObject End;
    private Cube player;
    // Start is called before the first frame update
    void Start()
    {
        player = new Cube();
    }

    // Update is called once per frame
    void Update()
    {
        if (!End.activeInHierarchy)
        {
            transform.position += new Vector3(player.WallSpeed, 0, 0) * player.WallSpeed * Time.deltaTime;
        }
    }
}
