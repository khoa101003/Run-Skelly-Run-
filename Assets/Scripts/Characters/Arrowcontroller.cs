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
        ObjectPoolManager.ReturnObjectToPool(gameObject);
    }
    void Update()
    {
        transform.Translate(Vector3.down * Time.deltaTime * speed); // Move the arrow forward at the specified speed
    }

    void OnTriggerEnter(Collider other)
    {
        ObjectPoolManager.ReturnObjectToPool(gameObject);
        if (other.CompareTag("Player"))
        {
            // Handle arrow hitting an enemy
            Debug.Log("Arrow hit the player!"); // Assuming PlayerController has a method to handle arrow collision
            other.GetComponent<PlayerController>()?.ArrowHit();
        }
        else if (other.CompareTag("Enemy"))
        {
            // Handle arrow hitting an enemy
            if (other.gameObject.TryGetComponent<BarbarianController>(out var enemy))
            {
                enemy.ArrowHit();
            }
            if (other.gameObject.TryGetComponent<RogueController>(out var rogue))
            {
                rogue.ArrowHit();
            }
            if (other.gameObject.TryGetComponent<KnightController>(out var knight))
            {
                knight.ArrowHit();
            }
        }
    }
}