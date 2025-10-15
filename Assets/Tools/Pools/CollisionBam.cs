using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionBam : MonoBehaviour
{
    Destructible _destructible;

    private void Start()
    {
        _destructible = GetComponent<Destructible>();
    }

    private void OnTriggerEnter(Collider collision)
    {
        //if (gameObject.layer == (int)LayerInGame.LayerPlayer)
        //    return;

        Destructible otherDestructible = collision.gameObject.GetComponent<Destructible>();
        if (!otherDestructible)
            return;

        if (collision.tag == "Finish")
        {
            _destructible.goDeathNoAnimation();
        }
        else
        {

            int otherHealth = otherDestructible.currentHealth;

            otherDestructible.getDamage(_destructible.currentHealth);
            GetComponent<Destructible>().getDamage(otherHealth);
        }
    }
}
