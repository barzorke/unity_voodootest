using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public float Speed = 0.1f;
    public float MaxRange = 5;

    public Spawner CannonSpawner;


    public Spawner EnemySpawner;
    public GameObject Cat;

    private void Start()
    {
        CannonSpawner.enabled = false;
        EnemySpawner.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKey(KeyCode.Q) ||
        //    Input.GetKey(KeyCode.A))
        //{
        //    transform.position += transform.right * -Speed;
        //}
        //if (Input.GetKey(KeyCode.D))
        //{
        //    transform.position += transform.right * +Speed;
        //}
        //float rightTrigger = Input.GetAxis("Fire1");
        //CannonSpawner.enabled = Input.GetKey(KeyCode.Space)
        //    || rightTrigger >= 0.5f;

        //transform.position = new Vector3(Mathf.Clamp(transform.position.x, -MaxRange, MaxRange),
        //    transform.position.y,
        //    transform.position.z);
    }

    public void OnAttack(InputValue input)
    {
        Debug.Log(input.isPressed);
        CannonSpawner.enabled = input.isPressed;
    }

    public void OnInteract(InputValue input)
    {
        EnemySpawner.enabled = input.isPressed;
        foreach (var item in Cat.transform.GetComponentsInChildren<Destructible>())
        {
            item.goDeath();
        }
    }
}
