using UnityEngine;
using System.Collections.Generic;
using System.Numerics;
using System.Diagnostics;
using System;
using UnityEngine.XR;
using System.Collections;
using Unity.VisualScripting;

public enum MoveDirection
{
    Up = 0,
    Down = 1,
    Left = 2,
    Right = 3
}
public enum CharacterState
{
    Idle,
    Moving,
    Attacking,
    Damaged,
    Died,
    Inactive
}
public class XZPos
{
    public int x;
    public int z;
    public XZPos(int x, int z)
    {
        this.x = x;
        this.z = z;
    }
    public override bool Equals(object obj)
    {
        if (!(obj is XZPos)) return false;
        XZPos other = (XZPos)obj;
        return x == other.x && z == other.z;
    }
    public override int GetHashCode()
    {
        return x * 397 ^ z;
    }
}

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private float moveSpeed = 5f;
    [SerializeField]
    private Rigidbody rb;

    [SerializeField]
    private Animator animator;
    private int health = 3;
    private XZPos currentTilePos;
    private List<MoveDirection> pathToGo = new List<MoveDirection>();
    private CharacterState currentState = CharacterState.Idle;
    private UnityEngine.Vector3 targetPosition;
    private UnityEngine.Quaternion targetRotation;
    [SerializeField]
    private GameObject model;
    [SerializeField]
    private CharacterSoundController soundController;

    void Awake()
    { // Set the tile width (assuming each tile is 1 unit wide)
        ChangeState(CharacterState.Idle);
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
    }
    void OnEnable()
    {
        health = 3;
        ChangeState(CharacterState.Idle);
        pathToGo.Clear();
        currentTilePos = null;
    }
    private void TeleportXZ(XZPos pos)
    {
        pathToGo.Clear();
        ChangeState(CharacterState.Inactive);
        currentTilePos = pos;
        UnityEngine.Vector3 startPosition = MapController.XZToPosition(currentTilePos);
        transform.position = new UnityEngine.Vector3(startPosition.x, 5, startPosition.z);
    }
    public void SetTargetPosition(UnityEngine.Vector3 direction, GameObject targetTile)
    {
        //UnityEngine.Debug.Log("Setting target position to " + direction);
        XZPos targetXZPos = MapController.PositionToXZ(direction);
        if (currentTilePos == null)
        {
            UnityEngine.Debug.LogError("Current tile position is null. Resetting to start position.");
            currentTilePos = MapController.GetStartXZPos();
            return;
        }
        if (targetXZPos == null)
        {
            UnityEngine.Debug.LogError("Target position is null. Cannot set target position.");
            return;
        }
        if (targetTile.CompareTag("Obstacle"))
        {

            pathToGo = MapController.GetShortestPath(currentTilePos, targetXZPos);
        }
        else if (targetTile.CompareTag("Path"))
        {
            //UnityEngine.Debug.Log("Target tile is a valid path. Finding path to target position.");
            pathToGo = PathFinder.FindValidPath(currentTilePos, targetXZPos);
            //UnityEngine.Debug.Log("Path found: " + pathToGo.Count + " steps.");
        }
        else
        {
            UnityEngine.Debug.LogError("Target tile is not a valid path or obstacle.");
            return;
        }
        //UnityEngine.Debug.Log(pathToGo.Count);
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

        if (currentTilePos == null)
        {
            currentTilePos = MapController.GetStartXZPos();
            UnityEngine.Debug.Log("Current tile position reset to start position at " + currentTilePos.x + ", " + currentTilePos.z);
        }
        if (model != null && targetRotation != null)
        {
            model.transform.rotation = UnityEngine.Quaternion.Slerp(model.transform.rotation, targetRotation, Time.deltaTime * 10f);
        }


        //UnityEngine.Debug.Log("Current state: " + currentState);
        //UnityEngine.Debug.Log("Path to go count: " + pathToGo?.Count);
        if (currentState == CharacterState.Idle && pathToGo != null && pathToGo.Count > 0)
        {
            Move(pathToGo[0]);
            pathToGo.RemoveAt(0);
        }

        if (Math.Abs(transform.position.x - targetPosition.x) < 0.2f &&
            Math.Abs(transform.position.z - targetPosition.z) < 0.2f)
        {
            transform.position = new UnityEngine.Vector3(targetPosition.x, transform.position.y, targetPosition.z);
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

    public void HandleObstacleCollision(StaticObstacleController obstacle)
    {
        // Handle the collision with the obstacle
        TakeDamage(1);
        // You can add more functionality here, like stopping the player or changing the path
    }

    private void ResetToStartPosition()
    {
        if (currentState == CharacterState.Died || currentState == CharacterState.Inactive)
        {
            //UnityEngine.Debug.LogWarning("Player is dead or inactive. Cannot reset to start position.");
            return;
        }
        TeleportXZ(MapController.GetStartXZPos());
        UnityEngine.Debug.Log("Player reset to start position at " + MapController.GetStartXZPos().x + ", " + MapController.GetStartXZPos().z);
    }
    public void ArrowHit()
    {
        // Handle the arrow hit logic here
        TakeDamage(1);
        soundController?.PlayArrowHitSound();
    }
    private void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
            return;
        }
        ChangeState(CharacterState.Damaged);
        StartCoroutine(WaitForHitAnim());
    }

    IEnumerator WaitForHitAnim()
    {
        yield return new WaitForSeconds(0.6f);
        ResetToStartPosition();
    }
    private void Die()
    {
        ChangeState(CharacterState.Died);
        GameController.GetInstance().LevelFailed();
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
        if (collision.gameObject.CompareTag("Path") && currentState == CharacterState.Inactive)
        {
            // Handle collision with path
            ChangeState(CharacterState.Idle);
            // You can add more functionality here, like updating the path or triggering an event
        }
    }
    public void ChestCollect()
    {
        animator?.SetTrigger("CompletedLevel");
        //look at the camera
        UnityEngine.Vector3 lookPos = Camera.main.transform.position;
        lookPos.y = transform.position.y; // Keep only horizontal rotation
        model.transform.LookAt(lookPos);// I out of time! 
    }
    public int GetHealth()
    {
        return health;
    }
}
