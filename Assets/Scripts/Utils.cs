using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Utils
{
    public static Quaternion RandomAngleDirection(Vector3 direction, float randomAngleMax)
    {
        float randomAngle = Random.Range(0, randomAngleMax);
        Quaternion rotation = Quaternion.AngleAxis(randomAngle, Random.onUnitSphere);

        Vector3 newRandomDirection = rotation * direction;

        return Quaternion.LookRotation(newRandomDirection);
    }
}
