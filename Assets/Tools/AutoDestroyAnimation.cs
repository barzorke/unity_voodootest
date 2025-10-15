using UnityEngine;
using System.Collections;

/// <summary>
/// Auto destroy this game object when the default animation clip is over or given time
/// </summary>
public class AutoDestroyAnimation : MonoBehaviour {

    private Animation _animation;
    public float AutoDestroyTimer = -1;


    void Start()
    {
        _animation = GetComponent<Animation>();
        StartCoroutine("Die");
    }

    private IEnumerator Die()
    {
        yield return new WaitForSeconds(
            AutoDestroyTimer > 0 ? AutoDestroyTimer : _animation.clip.length
            );
        Destroy(gameObject);
    }
}
