using UnityEngine;
using Unity;
using System.Collections;

public class ArrowController : MonoBehaviour
{
    [SerializeField]
    private float speed = 8.5f;

    void OnEnable()
    {
        StartCoroutine(TimeLifeCounter());
    }
    IEnumerator TimeLifeCounter()
    {
        yield return new WaitForSeconds(5f);
        ObjectPoolManager.ReuturnObjectToPool(gameObject);
    }
    void Update()
    {
        transform.Translate(Vector3.down * Time.deltaTime * speed); // Move the arrow forward at the specified speed
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Handle arrow hitting an enemy
            ObjectPoolManager.ReuturnObjectToPool(gameObject);
            Debug.Log("Arrow hit the player!");
            collision.gameObject.GetComponent<PlayerController>()?.ArrowHit(); // Assuming PlayerController has a method to handle arrow collision
        }
    }
}