using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mover : Singleton<Mover>
{
    public List<GameObject> ToMove;
    public float Speed;

    // Update is called once per frame
    void Update()
    {
        foreach (var item in ToMove)
        {
            item.transform.position += item.transform.forward * Speed;
        }
    }
}
