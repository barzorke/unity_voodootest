using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pipe : MonoBehaviour
{
    public GameObject Exit;

    private void OnTriggerEnter(Collider collision)
    {
        collision.transform.position = Exit.transform.position;
        collision.transform.rotation = Exit.transform.rotation;
    }
}
