using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Demultiple : MonoBehaviour
{
    public PoolManagerBase PoolManager;
    public int multiplier = 2;
    public float speedMult = 2;
    float forwardMoved = 1f;
    public float spawnRandomRadiusAngle = 20f;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.layer != (int)LayerInGame.LayerPlayer)
            return;

        Vector3 reflectedDirection = Vector3.Reflect(collision.gameObject.transform.forward, gameObject.transform.forward );
        float newSpeed = Mover.Instance.ToMove[collision.gameObject] * speedMult;


        Vector3 newPosition = GetComponent<Collider>().ClosestPointOnBounds(collision.transform.position)
            + -transform.forward * forwardMoved;

        PlaceGameObject(collision.gameObject, newPosition, reflectedDirection, newSpeed);

        for (int i = 1; i < multiplier; i++)
        {
            GameObject newPop = PoolManager.pop(0);
            PlaceGameObject(newPop, newPosition, reflectedDirection, newSpeed);
        }
    }

    void PlaceGameObject(GameObject objectToMove, Vector3 newPosition, Vector3 reflectedDirection, float newSpeed)
    {
        Transform objectToMoveTransform = objectToMove.transform;

        objectToMoveTransform.rotation = Utils.RandomAngleDirection(reflectedDirection, spawnRandomRadiusAngle);
        objectToMoveTransform.position = newPosition;

        Mover.Instance.ToMove[objectToMove] = newSpeed;

        objectToMove.layer = (int)LayerInGame.LayerPlayer;
    }
}
