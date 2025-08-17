using System;
using UnityEngine;
using System.Collections;
using Unity.VisualScripting; // Add this line
public class RogueController : MonoBehaviour
{
    private GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Update is called once per frame
    [SerializeField]
    private GameObject arrow;

    [SerializeField]
    private float fireInterval = 5;
    [SerializeField]
    private GameObject arrowDirector;
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void OnEnable()
    {
        StartCoroutine(FireArrowCoroutine());
    }

    void Update()
    {
        if (player == null)
        {
            player = MapController.GetPlayer();
            if (player == null)
            {
                Debug.LogError("Player GameObject not found. Ensure the player is initialized in MapController.");
                return;
            }
        }

        RotationTowardPlayer();
    }

    IEnumerator FireArrowCoroutine()
    {
        while (true)
        {
            FireArrow();
            yield return new WaitForSeconds(fireInterval);
        }
    }
    private void FireArrow()
    {
        if (arrow == null)
        {
            Debug.LogError("Arrow prefab is not assigned.");
            return;
        }
        animator.SetTrigger("Fire");
        StartCoroutine(WaitForAnimation());
        //GameObject arrowInstance = Instantiate(arrow, transform.position, transform.rotation);
        // Add any additional logic for the arrow, such as setting its direction or speed
    }
    IEnumerator WaitForAnimation()
    {
        yield return new WaitForSeconds(0.5f);
        ObjectPoolManager.SpawnObject(arrow, arrowDirector.transform.position, arrowDirector.transform.rotation);
    }
    private void RotationTowardPlayer()
    {
        if (player == null)
        {
            Debug.LogError("Player GameObject is null. Cannot rotate towards player.");
            return;
        }

        Vector3 direction = player.transform.position - transform.position;
        direction.y = 0; // Keep the rotation on the horizontal plane
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
    }
}
