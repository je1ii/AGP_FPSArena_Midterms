using UnityEngine;

public class FireRaycast : MonoBehaviour
{
    [SerializeField] private Camera gameCamera;
    [SerializeField] private GameObject grenadePrefab;

    [SerializeField] private float grenadeMinSpeed = 10f;
    [SerializeField] private float grenadeMaxSpeed = 20f;

    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private LayerMask grenadeLayer;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Finding a target...");
            Ray ray = gameCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, enemyLayer, QueryTriggerInteraction.Collide))
            {
                Debug.Log("Found one...");
                if (hit.transform.gameObject.CompareTag("Enemy"))
                {
                    Debug.Log($"Enemy Hit {hit.transform.gameObject.name}");

                    GameObject enemy = hit.transform.gameObject;
                    Enemy enemyScript = enemy.GetComponent<Enemy>();
                    if (enemyScript != null) enemyScript.TriggerDeath();
                    else Debug.Log("Enemy scirpt can't be found");
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            Debug.Log("Prepping to throw...");
            Ray ray = gameCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if(Physics.Raycast(ray, out hit, Mathf.Infinity, grenadeLayer, QueryTriggerInteraction.Collide))
            {
                if (grenadePrefab == null) return;

                Debug.Log("Thorwing grenade...");
                GameObject grenade = Instantiate(grenadePrefab, hit.point, grenadePrefab.transform.rotation);
                Rigidbody rb = grenade.GetComponent<Rigidbody>();
                rb.AddForce(Vector3.back * Random.Range(grenadeMinSpeed, grenadeMaxSpeed), ForceMode.Impulse);

                Grenade script = grenade.GetComponent<Grenade>();
                if (script != null) script.StartCount();
            }
        }

        Debug.DrawRay(gameCamera.transform.position, gameCamera.transform.forward * 100, Color.green);
    }
}
