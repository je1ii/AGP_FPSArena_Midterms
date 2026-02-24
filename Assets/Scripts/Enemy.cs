using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Animator anim;

    private void Start()
    {
        anim = this.GetComponent<Animator>();
    }

    public void TriggerDeath()
    {
        StartCoroutine(OnDeath());
    }

    private IEnumerator OnDeath()
    {
        anim.SetTrigger("Death");
        yield return new WaitForSeconds(1.5f);

        anim.enabled = false;
        yield return new WaitForSeconds(3f);

        Destroy(this.gameObject);
    }
}
