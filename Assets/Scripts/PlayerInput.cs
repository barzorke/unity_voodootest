using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public float Speed = 0.1f;
    public float MaxRange = 5;

    public Spawner CannonSpawner;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Q) ||
            Input.GetKey(KeyCode.A))
        {
            transform.position += transform.right * -Speed;
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.position += transform.right * +Speed;
        }
        float rightTrigger = Input.GetAxis("XRI_Right_Trigger");
        CannonSpawner.enabled = Input.GetKey(KeyCode.Space)
            || rightTrigger >= 0.5f;

        transform.position = new Vector3(Mathf.Clamp(transform.position.x, -MaxRange, MaxRange),
            transform.position.y,
            transform.position.z);
    }
}
