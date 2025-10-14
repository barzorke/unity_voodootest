using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Demultiple : MonoBehaviour
{
    public PoolManagerBase PoolManager;
    public int multiplier = 2;
    public float speedMult = 2;
     float forwardMove = 0f;
    public float spawnRandomRadiusAngle = 20f;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.layer != (int)LayerInGame.LayerPlayer)
            return;

        // Reflect the current velocity over the collision normal
        Vector3 reflectedDirection = Vector3.Reflect(collision.gameObject.transform.forward, gameObject.transform.forward );
        //Quaternion reflectionRotation = Quaternion.LookRotation(reflectedDirection);
        collision.transform.rotation = Quaternion.LookRotation(reflectedDirection);
        collision.transform.position += collision.transform.forward * forwardMove;

        float newSpeed = Mover.Instance.ToMove[collision.gameObject] * speedMult;
        Mover.Instance.ToMove[collision.gameObject] = newSpeed;


        for (int i = 1; i < multiplier; i++)
        {
            GameObject newPop = PoolManager.pop(0);
            Mover.Instance.ToMove[newPop] = newSpeed;

            
            newPop.layer = (int)LayerInGame.LayerPlayer;

            // Will collide again, so spawn it afar

            newPop.transform.position = collision.transform.position;// + new Vector3(1, 0, 0) * i * spawnRadius * ((i % 2 == 0) ? -1 : 1);

            float randomAngle = Random.Range(0, spawnRandomRadiusAngle);
            Quaternion rotation = Quaternion.AngleAxis(randomAngle, Random.onUnitSphere);

            Vector3 newRandomDiraction = rotation * reflectedDirection;


            newPop.transform.rotation = Quaternion.LookRotation(newRandomDiraction);// collision.gameObject.transform.rotation;
        }

    }
}
