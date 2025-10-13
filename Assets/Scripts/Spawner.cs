using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public PoolManagerBase _factory;

    public LayerInGame Tag;
    public float SpawnDelay = 1;
    public float SpawnRandomArea;

    private float _currentDelay;




    // Update is called once per frame
    private void Spawn()
    {
        GameObject spawned = _factory.pop(0);
        spawned.transform.position = transform.position + transform.right * Random.Range(-SpawnRandomArea, SpawnRandomArea);
        spawned.transform.rotation = transform.rotation;

        spawned.layer = (int)Tag;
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
        Gizmos.DrawWireCube(transform.position, new Vector3(1, SpawnRandomArea, 1));
    }
}
