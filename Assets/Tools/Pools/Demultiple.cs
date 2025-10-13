using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Demultiple : MonoBehaviour
{
    public PoolManagerBase PoolManager;
    public int multiplier = 2;
    public float speedMult = 2;
    public float forwardMove = 0.5f;
    public float spawnRadius = 0.3f;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.layer != (int)LayerInGame.LayerPlayer)
            return;

        collision.transform.position += collision.transform.forward * forwardMove;
        Mover.Instance.ToMove[collision.gameObject] *= speedMult;
        float speedCurrent = Mover.Instance.ToMove[collision.gameObject];

        for (int i = 1; i < multiplier; i++)
        {
            GameObject newPop = PoolManager.pop(0);
            Mover.Instance.ToMove[newPop] *= speedCurrent;

            newPop.transform.rotation = collision.gameObject.transform.rotation;
            newPop.layer = (int)LayerInGame.LayerPlayer;

            // Will collide again, so spawn it afar
          
            newPop.transform.position = collision.transform.position + new Vector3(1, 0, 0) * i * spawnRadius * ((i % 2 == 0) ? -1 : 1);
        }

    }
}
