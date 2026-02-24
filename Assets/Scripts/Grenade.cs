using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class Grenade : MonoBehaviour
{
    [SerializeField] private float radius = 2f;

    public void StartCount()
    {
        StartCoroutine(Explode());
    }

    private IEnumerator Explode()
    {
        yield return new WaitForSeconds(Random.Range(1.5f, 3f));

        Collider[] hits = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                Debug.Log($"Enemy Hit {hit.transform.gameObject.name}");

                GameObject enemy = hit.transform.gameObject;
                Enemy enemyScript = enemy.GetComponent<Enemy>();
                if (enemyScript != null) enemyScript.TriggerDeath();
                else Debug.Log("Enemy scirpt can't be found");
            }
        }

        Destroy(this.gameObject);
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
