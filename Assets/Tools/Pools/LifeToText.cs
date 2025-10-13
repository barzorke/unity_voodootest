using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeToText : MonoBehaviour, DestructibleInterface
{
    public TMPro.TextMeshPro _text;
    public Destructible destructible;

    void DestructibleInterface.objectTakeDamage(GameObject theGameObject, int dmg)
    {
        UpdateText();
    }

    private void UpdateText()
    {
        _text.text = destructible.currentHealth.ToString();
    }

    void DestructibleInterface.OnAlive(GameObject aliveObject)
    {
        enabled = true;
        UpdateText();
    }

    void DestructibleInterface.OnDeath(GameObject deadObject)
    {
        enabled = false;
    }

    private void Start()
    {
        destructible.privateDestructibleInterfacesListenner.Add(this);
        UpdateText();
    }
}
