using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartAnimRandomFrame : MonoBehaviour
{
    void Start()
    {

        GetComponent<Animator>().Play(0, -1, Random.value);
    }
}
