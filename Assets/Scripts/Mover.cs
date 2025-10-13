using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mover : Singleton<Mover>
{
    public Dictionary<GameObject, float> ToMove = new Dictionary<GameObject, float>();

    // Update is called once per frame
    void Update()
    {
        foreach (var item in ToMove)
        {
            item.Key.transform.position += item.Key.transform.forward * item.Value;
        }
    }
}
