#define DIE_ACTIVATION
//#define DIE_MOVE

//#define FADEINOUT

using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class Destructible : MonoBehaviour
{
    public static List<DestructibleInterface> destructibleInterfacesListenner = new List<DestructibleInterface>();
    public List<DestructibleInterface> privateDestructibleInterfacesListenner = new List<DestructibleInterface>();

    public enum DieType
    {
        Destroy,
        Desactivate,
        JustMove,
        HandledSomewhereElse
    }

    public bool IsInvulnerable = false;

    [SerializeField]
    private LayerMask _maskForShield;
    public DieType dieType = DieType.Desactivate;
    public bool IsHealthPoints;

    public int MaximumHealth = 100;
    public int damageReduction = 0;
    public int currentHealth;
    public float invulnerableTimeAfterDamage = 5;
    public float forceShieldExplosionPower = 2000;
    public float forceShieldRadius = 10;

    float timeToFadeIn = 3;

    public UnvulnerableMode unvulnerableMode = UnvulnerableMode.none;
    public float blinkInvulnerableSpeed = 0.5f;

    public GameObject forceFieldObject;

    public bool IsAlive { get; private set; } = true;

    public enum UnvulnerableMode
    {
        none,
        blink,
        forceShield
    }

    public GameObject[] dieEffects;
    public GameObject[] getDamageEffects;
    public AudioClip[] dieSoundEffects;
    public float SoundVolume = 1;
    public AudioClip[] getDamageSoundEffects;

    public GameObject[] dyingEffects;
    public float[] lifeForDyingEffects;

    bool currentlyInvulnerable = false;

    //   public int timeToDie = 2;


    //public GameObject OtherObjectToDestroy = null;

#if DIE_MOVE
    public bool isKinematic;
#endif

    // SPECIAL ASTEROIDES
    public void Awake()
    {
        currentHealth = MaximumHealth;
#if DIE_MOVE
        if (rigidbody)
        isKinematic = rigidbody.isKinematic;
#endif
    }

    void Start()
    {
        if (forceFieldObject)
        {
            forceFieldObject = Instantiate(forceFieldObject, transform.position, transform.rotation * Quaternion.Euler(new Vector3(0, 90, 0))) as GameObject;
            forceFieldObject.transform.parent = transform;
        }
        if (dyingEffects != null)
        {
            foreach (GameObject e in dyingEffects)
            {
                e.SetActive(false);
            }
        }
    }

    IEnumerator blink()
    {
        currentlyInvulnerable = true;
        float currentTimeBlink = 0;

        while (currentTimeBlink < invulnerableTimeAfterDamage)
        {
            currentTimeBlink += Time.deltaTime;

            Renderer[] rs = GetComponentsInChildren<Renderer>();
            foreach (Renderer r in rs)
                r.enabled = !r.enabled;

            yield return null;
        }

        goVulnerable();
        currentlyInvulnerable = false;
    }

    IEnumerator forceShield()
    {
        currentlyInvulnerable = true;

        forceFieldObject.SetActive(true);

        StartCoroutine(scaleOnTimeUp(forceFieldObject));

        float currentTimeBlink = 0;

        while (currentTimeBlink < invulnerableTimeAfterDamage)
        {
            currentTimeBlink += Time.deltaTime;

            Vector3 explosionPos = transform.position;
            Collider[] colliders = Physics.OverlapSphere(explosionPos, forceShieldRadius, _maskForShield);
            foreach (Collider hit in colliders)
            {
                var dir = (hit.transform.position - transform.position).normalized;

                var moveable = hit.GetComponent<Rigidbody>();
                if (moveable )
                {
                    moveable.isKinematic = false;

                    moveable.velocity = dir * forceShieldExplosionPower;
                }
                else
                {
                    Destructible dest = hit.GetComponent<Destructible>();
                    if (dest)
                    {
                        dest.goDeath();
                    }
                }

                // if (hit && hit.GetComponent<Rigidbody>() && !hit.GetComponent<Rigidbody>().isKinematic)
                //     hit.GetComponent<Rigidbody>().AddForce(dir * forceShieldExplosionPower);
            }

            yield return new WaitForFixedUpdate();
        }

        StartCoroutine(scaleOnTimeDown(forceFieldObject)); ;
    }

    IEnumerator scaleOnTimeUp(GameObject o)
    {
        float forceShieldRadiusMax = 2;

        float totalTime = 0.3f;
        float currentTime = 0;
        float startScale = 0;
        float difToEndScale = 1;
        float endScale = forceShieldRadiusMax * (1 + difToEndScale);

        while (Mathf.Abs(endScale - forceShieldRadiusMax) > 0.1f)
        {
            currentTime = 0;

            while (currentTime < totalTime)
            {
                currentTime += Time.deltaTime;

                o.transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, currentTime / totalTime);

                yield return null;
            }

            totalTime /= 2;
            difToEndScale /= 2;
            startScale = endScale;
            if (endScale > forceShieldRadiusMax)
                endScale = forceShieldRadiusMax * (1 - difToEndScale);
            else
                endScale = forceShieldRadiusMax * (1 + difToEndScale);


        }

        o.transform.localScale = Vector3.one * forceShieldRadiusMax;
    }

    IEnumerator scaleOnTimeDown(GameObject o)
    {
        float totalTime = 1;
        float currentTime = 0;
        float startScale = o.transform.localScale.x;

        float endScale = 0;

        while (currentTime < totalTime)
        {
            currentTime += Time.deltaTime;

            o.transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, currentTime / totalTime);

            yield return null;
        }
        currentlyInvulnerable = false;
        forceFieldObject.SetActive(false);
    }

    public void goVulnerable()
    {

        Renderer[] rs = GetComponentsInChildren<Renderer>();
        foreach (Renderer r in rs)
            r.enabled = true;

        GetComponent<Renderer>().enabled = true;

        //    foreach(DestructibleInterface d in destructibleInterfacesListenner)
        //        d.objetGetVulnerable(this.gameObject);
    }

    public void goUnvulnerable()
    {
        switch (unvulnerableMode)
        {
            case UnvulnerableMode.blink:
                StartCoroutine("blink");
                break;
            case UnvulnerableMode.forceShield:
                StartCoroutine("forceShield");
                break;
        }
    }

    public void getHeal(int heal)
    {
        currentHealth = Mathf.Clamp(currentHealth + heal, 0, MaximumHealth);

        updateDyingEffects();
    }

    public void updateDyingEffects()
    {
        for (int i = 0; i < lifeForDyingEffects.Length; i++)
        {
            if (lifeForDyingEffects[i] > currentHealth)
            {
                dyingEffects[i].SetActive(true);
            }
            else
            {
                dyingEffects[i].SetActive(false);
            }
        }
    }

    // return true if killed
    public bool getDamage(int dmg)
    {

        if (IsInvulnerable || currentlyInvulnerable || currentHealth <= 0)
        {
            return false;
        }

        if (dmg > damageReduction)
        {
            if (IsHealthPoints)
            {
                currentHealth--;
            }
            else
            {
                currentHealth -= dmg - damageReduction;
            }
#if UNITY_ANDROID
            if (tag == "Player" && Player._this.isVibration)
                Handheld.Vibrate();
#endif
            if (getDamageSoundEffects.Length != 0)
                AudioManager.Instance.PlaySound(getDamageSoundEffects[Random.Range(0, getDamageSoundEffects.Length)]);

            if (getDamageEffects.Length > 0)
                Instantiate(getDamageEffects[Random.Range(0, getDamageEffects.Length)], transform.position, Random.rotation);
            // print(currentHealth);



            if (currentHealth <= 0)
            {
                goDeath();
                return true;
            }
            else
            {
                foreach (DestructibleInterface d in destructibleInterfacesListenner)
                    d.objectTakeDamage(this.gameObject, dmg);

                foreach (DestructibleInterface d in privateDestructibleInterfacesListenner)
                    d.objectTakeDamage(this.gameObject, dmg);

                goUnvulnerable();

                updateDyingEffects();

            }
        }
        
        return false;
    }

    public virtual void goDeath()
    {
        if (IsAlive)
        {
            //	print(this.name + " is dead");

            // Die Animation
#if UNITY_ANDROID
            if (tag == "Player" && Player._this.isVibration)
                Handheld.Vibrate();
#endif
            foreach (GameObject anim in dieEffects)
            {
                Quaternion direction;
                if (GetComponent<Rigidbody>() && GetComponent<Rigidbody>().velocity != Vector3.zero)
                {
                    direction = Quaternion.LookRotation(-GetComponent<Rigidbody>().velocity);
                }
                else
                {
                    direction = Quaternion.LookRotation(transform.forward);
                }
                Instantiate(anim, transform.position, direction);
                //   ob.transform.parent = transform.parent;

                // Is there another object we should destroy when this object is killed?
                //Destroy(ob, timeToDie);
            }

            if (dieSoundEffects.Length > 0)
                AudioManager.Instance.PlaySound(dieSoundEffects[Random.Range(0, dieSoundEffects.Length)], SoundVolume);



            goDeathNoAnimation();
        }

    }

    public void goDeathNoAnimation()
    {
        if (IsAlive)
        {
            currentHealth = 0;
            foreach (DestructibleInterface d in destructibleInterfacesListenner)
            {
                d.OnDeath(gameObject);
            }

            foreach (DestructibleInterface d in privateDestructibleInterfacesListenner)
            {
                d.OnDeath(gameObject);
            }

            foreach (Transform child in transform)
            {
                if (child.gameObject.tag == "ParticleToClean")
                {
                    Destroy(child.gameObject);
                }
            }

            goDeathNoAnimationNoBroadcastListenner();
        }
    }

    public void goDeathNoAnimationNoBroadcastListenner()
    {
        StopAllCoroutines();
        if (forceFieldObject)
            forceFieldObject.SetActive(false);

        switch (dieType)
        {
            case DieType.JustMove:
                GetComponent<Renderer>().enabled = false;

                foreach (Collider c in GetComponents<Collider>())
                {
                    c.enabled = false;
                }

                if (GetComponent<Rigidbody>())
                    GetComponent<Rigidbody>().velocity = Vector3.zero;



                //  transform.position = new Vector3(float.MaxValue, 0, 0);
                break;

            case DieType.Desactivate:
                gameObject.SetActive(false);
                break;

            case DieType.Destroy:
                Destroy(gameObject);
                break;

            case DieType.HandledSomewhereElse:
                break;
            default:
                Debug.LogWarning("No death type");
                break;
        }

        IsAlive = false;

        foreach (GameObject e in dyingEffects)
        {
            e.SetActive(false);
        }
    }

    public virtual void goAlive()
    {
        IsAlive = true;

        switch (dieType)
        {
            case DieType.JustMove:
                GetComponent<Renderer>().enabled = true;

                foreach (Collider c in GetComponents<Collider>())
                {
                    c.enabled = true;
                }
                break;

            case DieType.Desactivate:
                gameObject.SetActive(true);
                break;

            case DieType.Destroy:

                break;
        }


        if (forceFieldObject)
            forceFieldObject.SetActive(false);

        currentlyInvulnerable = false;

        foreach (DestructibleInterface d in privateDestructibleInterfacesListenner)
        {
            d.OnAlive(gameObject);
        }
        foreach (DestructibleInterface d in destructibleInterfacesListenner)
        {
            d.OnAlive(gameObject);
        }

        currentHealth = MaximumHealth;

        if (dyingEffects != null)
        {
            foreach (GameObject e in dyingEffects)
            {
                e.SetActive(false);
            }
        }

#if FADEINOUT
        StartCoroutine(fadeIn());
#endif
    }

    IEnumerator fadeIn()
    {
        Color c = GetComponent<Renderer>().material.color;
        c.a = 0;
        GetComponent<Renderer>().material.color = c;

        float currentTime = 0;

        while (currentTime < timeToFadeIn)
        {
            currentTime += Time.deltaTime;
            yield return null;
            c.a = Mathf.Lerp(0, 1, currentTime / timeToFadeIn);
            GetComponent<Renderer>().material.color = c;
        }
        c.a = 1;
        GetComponent<Renderer>().material.color = c;
    }

    /* void OnDrawGizmos()
     {
         Gizmos.DrawWireSphere(transform.position, forceShieldRadius);
        
     }*/
}
