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
    private CharacterState currentState = CharacterState.Idle;
    [SerializeField]
    private CharacterSoundController soundController;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void OnEnable()
    {
        currentState = CharacterState.Idle;
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = true; // Enable collider to allow interactions
        }
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false; // Make the Rigidbody non-kinematic to allow physics interactions
            rb.detectCollisions = true;
        }
        StartCoroutine(FireArrowCoroutine());
    }

    void Update()
    {
        if (currentState == CharacterState.Died || currentState == CharacterState.Inactive)
        {
            return; // Skip update if dead or inactive
        }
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
        yield return new WaitForSeconds(4f); // Initial delay before firing arrows
        while (true)
        {
            if (currentState == CharacterState.Died || currentState == CharacterState.Inactive)
                break; // Exit the loop if dead or inactive
            FireArrow();
            soundController?.PlayFireArrowSound();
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

    public void ArrowHit()
    {
        soundController?.PlayArrowHitSound();
        animator.SetTrigger("Die");
        currentState = CharacterState.Died; // Set the state to Died
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false; // Disable collider to prevent further interactions
        }
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true; // Make the Rigidbody kinematic to stop physics interactions
            rb.detectCollisions = false;
        }
        StartCoroutine(HandleDeath());
    }
    IEnumerator HandleDeath()
    {
        yield return new WaitForSeconds(0.5f);
        soundController?.PlayDeathSound();
        // Handle death logic here
        yield return new WaitForSeconds(2f);
        gameObject.SetActive(false); // Return the object to the pool after a delay
    }
}
