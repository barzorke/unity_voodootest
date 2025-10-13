using UnityEngine;
using System.Collections.Generic;

public class PoolManagerBase : MonoBehaviour, DestructibleInterface
{
    public float spawnSpeed = 0.05f;

    public static List<GameObject> PoolGameObjectInGame = new List<GameObject>();

	protected List<Stack<GameObject>> pools = new List<Stack<GameObject>>();

	[HideInInspector]
	public List<GameObject> roots;
	
	public GameObject objectToInstantiate;
	
	public int numberToPreInstantiate;
	
	public List<int> pallierDeVie;
	
	public float coefSizeHealh = 1;
	
	public int currentSpawned = 0;

	protected int id = 0;



    /*
     * public int numberInPool;
     * void Update()
    {
          numberInPool = 0;
        for (int i =0; i< pools.Count; i++)
        {
            numberInPool += pools[i].Count;
        }
    }*/

    protected virtual void Awake()
    {
        for (int i = 0; i < pallierDeVie.Count; i++)
        {
            GameObject root = new GameObject("Etage " + pallierDeVie[i]);
            root.transform.parent = transform;
            root.transform.localScale = Vector3.one * (pallierDeVie[i] * coefSizeHealh);
            root.AddComponent<Destructible>().MaximumHealth = pallierDeVie[i];

            roots.Add(root);
            pools.Add(new Stack<GameObject>());

            // MOVE
            for (int j = 0; j < numberToPreInstantiate; j++)
            {
                GameObject o = generate(i);
                o.GetComponent<Destructible>().goDeathNoAnimationNoBroadcastListenner();

                pools[i].Push(o);
                
            }
        }
    }

    protected virtual GameObject generate(int etage)
    {
        GameObject toPop = Instantiate(objectToInstantiate) as GameObject;
#if UNITY_EDITOR
        toPop.name += " " + id;
        id++;
#endif
        toPop.transform.parent = roots[etage].transform;
        toPop.transform.localScale = Vector3.one;

        toPop.GetComponent<Destructible>().privateDestructibleInterfacesListenner.Add(this);
        toPop.GetComponent<Destructible>().MaximumHealth = roots[etage].GetComponent<Destructible>().MaximumHealth;

        Mover.Instance.ToMove.Add(toPop, 1);

        return toPop;
    }

    public GameObject pop(int etage)
    {
        GameObject toPop;
        //if (pools[etage].Count > 0)
        //{
        try
        {
            toPop = pools[etage].Pop();
        }
        catch (System.InvalidOperationException)
        {
            toPop = generate(etage);
#if UNITY_EDITOR
            toPop.name += "Extra";
#endif
        }
        //else
        //   {
        //      toPop = generate(etage);
        //      toPop.name += "Extra";
        //   }

        toPop.GetComponent<Destructible>().goAlive();

        Mover.Instance.ToMove[toPop] = spawnSpeed;

        return toPop;
    }

    public void OnDeath(GameObject deadObject) 
    {
        //  Debug.Log(deadObject.name + " destroyed");
        // MOVE
        //Debug.Log (pools [etage].Count);

        //Debug.Log (pools [etage].Count);
        pools[0].Push(deadObject);
        PoolGameObjectInGame.Remove(deadObject);
        currentSpawned--;
    }

    public void OnAlive(GameObject aliveObject) 
    {
        PoolGameObjectInGame.Add(aliveObject);
        currentSpawned++;
    }

    public void objectTakeDamage(GameObject theGameObject, int dmg)
    { }
	
}
