using UnityEngine;
using System.Collections.Generic;
using System;
using System.Collections;
using Unity.VisualScripting;
using Unity.Mathematics;
public class BarbarianController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private float moveSpeed = 5f;
    [SerializeField]
    private Rigidbody rb;

    private XZPos baseTilePos;
    private XZPos currentTilePos;
    private List<MoveDirection> pathToGo = new List<MoveDirection>();
    private CharacterState currentState = CharacterState.Idle;
    private UnityEngine.Vector3 targetPosition;

    [SerializeField]
    private GameObject model;
    private Animator animator;
    UnityEngine.Quaternion targetRotation;
    [SerializeField]
    private CharacterSoundController soundController;

    void Awake()
    {
        ChangeState(CharacterState.Idle);
        rb = GetComponent<Rigidbody>();
        animator = model?.GetComponent<Animator>();
    }
    void OnEnable()
    {
        ChangeState(CharacterState.Idle);
        pathToGo.Clear();
        StartCoroutine(Start());
        baseTilePos = null;
        currentTilePos = null;
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = true; // Enable collider to allow interactions
        }

        if (rb != null)
        {
            rb.isKinematic = false; // Make the Rigidbody non-kinematic to allow physics interactions
            rb.detectCollisions = true;
        }
    }
    void OnDisable()
    {
        ChangeState(CharacterState.Inactive);
        pathToGo.Clear();
        baseTilePos = null;
        currentTilePos = null;
    }
    IEnumerator Start()
    {
        yield return new WaitForSeconds(2f);
        baseTilePos = MapController.PositionToXZ(transform.position);
        currentTilePos = new XZPos(baseTilePos.x, baseTilePos.z);
        targetPosition = gameObject.transform.position;
        ChangeState(CharacterState.Idle);
        StartCoroutine(PickRandomMove());
    }
    private void ChangeState(CharacterState newState)
    {
        if (currentState == newState) return;
        currentState = newState;

        if (currentState == CharacterState.Idle)
        {
            animator?.SetInteger("Speed", 0);
        }
        else if (currentState == CharacterState.Moving)
        {
            animator?.SetInteger("Speed", 5);
        }
        else if (currentState == CharacterState.Died)
        {
            animator?.SetTrigger("Die");
        }
        else if (currentState == CharacterState.Damaged)
        {
            animator?.SetTrigger("Hit");
        }
        else if (currentState == CharacterState.Attacking)
        {
            animator?.SetTrigger("Attack");
        }
        else if (currentState == CharacterState.Inactive)
        {
            animator?.SetTrigger("Inactive");
        }
    }
    IEnumerator PickRandomMove()
    {
        while (true)
        {
            if (currentState == CharacterState.Died || currentState == CharacterState.Inactive)
                break;
            {
                yield return null; // Skip further processing if dead or inactive
            }
            yield return new WaitForSeconds(UnityEngine.Random.Range(2f, 2.5f)); // Random delay between moves
            if (currentTilePos != null)
            {

                if (currentState == CharacterState.Idle && pathToGo.Count == 0)
                {
                    // Pick a random direction
                    int randomDirection = UnityEngine.Random.Range(0, 4 + 3 * (currentTilePos != baseTilePos ? 1 : 0)); // 3 additional chances to reset to start position
                    if (randomDirection >= 4)
                    {
                        // Reset to start position with 1/3 chance
                        MoveToXZ(baseTilePos);
                        Debug.Log("Barbarian reset to start position at " + baseTilePos.x + ", " + baseTilePos.z);
                    }
                    else
                    {
                        int[] dx = { 0, 1, 0, -1 };
                        int[] dz = { 1, 0, -1, 0 };
                        // Move in the chosen direction
                        XZPos tmp = new XZPos(currentTilePos.x + dx[randomDirection], currentTilePos.z + dz[randomDirection]);
                        if (tmp != MapController.GetEndXZPos() && tmp != MapController.GetStartXZPos())
                            MoveToXZ(tmp);
                    }
                }
            }
            //yield return new WaitForSeconds(UnityEngine.Random.Range(2f, 5f)); // Random delay between moves
        }
    }
    private void MoveToXZ(XZPos targetXZPos)
    {

        if (targetXZPos == null)
        {
            return;
        }
        GameObject targetTile = MapController.GetTile(targetXZPos);
        if (targetTile == null)
        {
            Debug.LogError("Target tile is null. Cannot move to a non-existent tile.");
            return;
        }
        if (targetTile.CompareTag("Obstacle"))
        {
        }
        else if (targetTile.CompareTag("Path"))
        {
            pathToGo = PathFinder.FindValidPath(currentTilePos, targetXZPos);
        }
        else
        {
            UnityEngine.Debug.LogError("Target tile is not a valid path or obstacle.");
            return;
        }
        //UnityEngine.Debug.Log(pathToGo.Count);
    }

    private void Move(MoveDirection direction)
    {
        switch (direction)
        {
            case MoveDirection.Up:
                MoveUp();
                break;
            case MoveDirection.Down:
                MoveDown();
                break;
            case MoveDirection.Left:
                MoveLeft();
                break;
            case MoveDirection.Right:
                MoveRight();
                break;
        }
        soundController?.PlayMoveSound();
    }
    private void ChangeRotation(UnityEngine.Vector3 direction)
    {
        if (direction == UnityEngine.Vector3.zero) return;
        targetRotation = UnityEngine.Quaternion.LookRotation(direction);
    }

    private void MoveUp()
    {
        ChangeState(CharacterState.Moving);
        currentTilePos.z += 1;
        targetPosition = MapController.XZToPosition(currentTilePos);
        targetPosition.y = transform.position.y;
        ChangeRotation(new UnityEngine.Vector3(0, 0, 1));
    }
    private void MoveDown()
    {
        ChangeState(CharacterState.Moving);
        currentTilePos.z -= 1;
        targetPosition = MapController.XZToPosition(currentTilePos);
        targetPosition.y = transform.position.y;
        ChangeRotation(new UnityEngine.Vector3(0, 0, -1));
    }
    private void MoveLeft()
    {
        ChangeState(CharacterState.Moving);
        currentTilePos.x -= 1;
        targetPosition = MapController.XZToPosition(currentTilePos);
        targetPosition.y = transform.position.y;
        ChangeRotation(new UnityEngine.Vector3(-1, 0, 0));
    }
    private void MoveRight()
    {
        ChangeState(CharacterState.Moving);
        currentTilePos.x += 1;
        targetPosition = MapController.XZToPosition(currentTilePos);
        targetPosition.y = transform.position.y; // Maintain the player's current height
        ChangeRotation(new UnityEngine.Vector3(1, 0, 0));
    }
    // Update is called once per frame
    void Update()
    {
        if (currentState == CharacterState.Died || currentState == CharacterState.Inactive)
        {
            return; // Skip update if dead or inactive
        }
        if (currentState == CharacterState.Idle && pathToGo != null && pathToGo.Count > 0)
        {
            Move(pathToGo[0]);
            pathToGo.RemoveAt(0);
        }

        if (model != null && targetRotation != null)
        {
            model.transform.rotation = UnityEngine.Quaternion.Slerp(model.transform.rotation, targetRotation, Time.deltaTime * 10f);
        }

        if (Math.Abs(transform.position.x - targetPosition.x) < 0.2f &&
            Math.Abs(transform.position.z - targetPosition.z) < 0.2f)
        {
            //transform.position = new UnityEngine.Vector3(targetPosition.x, transform.position.y, targetPosition.z);
            ChangeState(CharacterState.Idle);
            if (pathToGo.Count > 0)
            {
                Move(pathToGo[0]);
                pathToGo.RemoveAt(0);
            }
        }
        else if (currentState == CharacterState.Moving)
        {
            //rb.MovePosition(UnityEngine.Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime));
            //rb.linearVelocity = (targetPosition - transform.position).normalized * moveSpeed;
            //transform.position = UnityEngine.Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            transform.Translate((targetPosition - transform.position).normalized * moveSpeed * Time.deltaTime);
            rb.linearVelocity = UnityEngine.Vector3.zero;
            rb.angularVelocity = UnityEngine.Vector3.zero;
            rb.angularDamping = UnityEngine.Mathf.Infinity; // Prevents rotation during movement
        }
    }

    private void TeleportXZ(XZPos pos)
    {
        pathToGo.Clear();
        ChangeState(CharacterState.Idle);
        currentTilePos = pos;
        UnityEngine.Vector3 startPosition = MapController.XZToPosition(currentTilePos);
        transform.position = new UnityEngine.Vector3(startPosition.x, 5, startPosition.z);
    }
    private void ResetToStartPosition()
    {

        TeleportXZ(baseTilePos);
        UnityEngine.Debug.Log("Barbarian reset to start position at " + baseTilePos.x + ", " + baseTilePos.z);
    }

    public void ArrowHit()
    {
        soundController?.PlayArrowHitSound();
        ChangeState(CharacterState.Died);
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false; // Disable collider to prevent further interactions
        }

        if (rb != null)
        {
            rb.isKinematic = true; // Make the Rigidbody kinematic to stop physics interactions
            rb.detectCollisions = false;
        }
        pathToGo.Clear();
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
