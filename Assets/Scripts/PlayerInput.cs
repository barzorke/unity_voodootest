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

    public AudioClip Music;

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
        
        CannonSpawner.enabled = !CannonSpawner.enabled;
    }

    public void OnInteract(InputValue input)
    {
        EnemySpawner.enabled = !EnemySpawner.enabled;
       if (!isdead)
        {
            StartCoroutine(Die());
        }
    }
    bool isdead;
    IEnumerator Die()
    {
        isdead = true;
        foreach (var item in Cat.transform.GetComponentsInChildren<Destructible>())
        {
            yield return new WaitForSeconds(0.1f);
            item.goDeath();
        }

        yield return new WaitForSeconds(1);
        AudioManager.Instance.PlayMusic(Music);
    }
}
