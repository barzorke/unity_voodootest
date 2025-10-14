using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Follow : MonoBehaviour
{
    public float Speed = 1;
    public GameObject ToFollow;

    // Update is called once per frame
    void Update()
    {
        
        gameObject.transform.position = Vector3.Lerp(gameObject.transform.position, ToFollow.transform.position, Speed);
        gameObject.transform.rotation = Quaternion.Lerp(gameObject.transform.rotation, ToFollow.transform.rotation, Speed);
    }
}
