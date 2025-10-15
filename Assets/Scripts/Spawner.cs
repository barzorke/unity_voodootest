using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public PoolManagerBase _factory;

    public LayerInGame Tag;
    public float SpawnDelay = 1;
    public Vector2 SpawnRandomArea = new Vector2(5,5);

    public AudioClip SpawnSound;

    private float _currentDelay;

    public float spawnRandomRadiusAngle = 15;


    // Update is called once per frame
    private void Spawn()
    {
        GameObject spawned = _factory.pop(0);
        spawned.transform.position = transform.position
            + transform.right * Random.Range(-SpawnRandomArea.x, SpawnRandomArea.x)
            + transform.up * Random.Range(-SpawnRandomArea.y, SpawnRandomArea.y);


        float randomAngle = Random.Range(0, spawnRandomRadiusAngle);
        Quaternion rotation = Quaternion.AngleAxis(randomAngle, Random.onUnitSphere);

        Vector3 newRandomDiraction = rotation * transform.forward;

        spawned.transform.rotation = Quaternion.LookRotation(newRandomDiraction);// transform.rotation;

        spawned.layer = (int)Tag;

        if (SpawnSound)
            AudioManager.Instance.PlaySound(SpawnSound);
    }

    private void Update()
    {
        _currentDelay += Time.deltaTime;

        if (_currentDelay >= SpawnDelay)
        {
            _currentDelay = 0;
            Spawn();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(SpawnRandomArea.x, SpawnRandomArea.y, 1));
    }
}
