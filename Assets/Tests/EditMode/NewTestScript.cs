using System.Collections;
using System.Collections.Generic;
using Assets.Script;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class NewTestScript
{
    [Test]
    public void TestLevelCreate()
    {
        TypeXY typeXY = new TypeXY();
        TextAsset levelData = Resources.Load<TextAsset>("Levels/level1");
        ObstacleData[] obstacles = typeXY.LoadObstacles(levelData);
        Assert.IsTrue(obstacles.Length == 1003);
    }

    [UnityTest]

    public IEnumerator TestCollision()
    {
        GameObject controllerObject = new GameObject();
        GameController controller = controllerObject.AddComponent<GameController>();

        GameObject Unicon = MonoBehaviour.Instantiate(Resources.Load<GameObject>("Prefabs/Unicon"));
        GameObject Spike = MonoBehaviour.Instantiate(Resources.Load<GameObject>("Prefabs/Spike"));
        Collision2D obj = (Collision2D)(object)Spike.GetComponent("SpikeCollider");

        controller.Start();
        controller.Unicon = Unicon.transform;
        controller.GetUnicon().transform.position = Spike.transform.position;
        controller.OnCollisionEnter2D(obj);
        yield return null;

        Assert.IsTrue(controller.GetPlayer().IsDead);
        Assert.IsTrue(controller.IsReload);
        Object.Destroy(controllerObject);
    }
}
