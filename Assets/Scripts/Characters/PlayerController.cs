using UnityEngine;
using System.Collections.Generic;
using System.Numerics;
using System.Diagnostics;
using System;

public enum MoveDirection
{
    Up = 0,
    Down = 1,
    Left = 2,
    Right = 3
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
    private int health = 3;

    private float tileWidth; // Assuming each tile is 1 unit wide, adjust as necessary

    private XZPos currentTilePos;
    private List<MoveDirection> pathToGo = new List<MoveDirection>();
    private bool isReady = true;
    private UnityEngine.Vector3 targetPosition;

    void Awake()
    {
        tileWidth = MapController.GetTileWidth(); // Set the tile width (assuming each tile is 1 unit wide)
        currentTilePos = MapController.GetStartXZPos();
        isReady = true;
        rb = GetComponent<Rigidbody>();
    }
    void OnEnable()
    {
        health = 3;
        isReady = true;
        pathToGo.Clear();
        currentTilePos = null;
    }
    public void SetTargetPosition(UnityEngine.Vector3 direction, GameObject targetTile)
    {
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
    }

    private void MoveUp()
    {
        isReady = false;
        currentTilePos.z += 1;
        targetPosition = MapController.XZToPosition(currentTilePos);
        targetPosition.y = transform.position.y;

    }
    private void MoveDown()
    {
        isReady = false;
        currentTilePos.z -= 1;
        targetPosition = MapController.XZToPosition(currentTilePos);
        targetPosition.y = transform.position.y;
    }
    private void MoveLeft()
    {
        isReady = false;
        currentTilePos.x -= 1;
        targetPosition = MapController.XZToPosition(currentTilePos);
        targetPosition.y = transform.position.y;
    }
    private void MoveRight()
    {
        isReady = false;
        currentTilePos.x += 1;
        targetPosition = MapController.XZToPosition(currentTilePos);
        targetPosition.y = transform.position.y; // Maintain the player's current height
    }
    // Update is called once per frame
    void Update()
    {
        if (currentTilePos == null)
        {
            currentTilePos = MapController.GetStartXZPos();
            UnityEngine.Debug.Log("Current tile position reset to start position at " + currentTilePos.x + ", " + currentTilePos.z);
        }
        if (isReady && pathToGo != null && pathToGo.Count > 0)
        {
            Move(pathToGo[0]);
            pathToGo.RemoveAt(0);
        }

        if (Math.Abs(transform.position.x - targetPosition.x) < 0.1f &&
            Math.Abs(transform.position.z - targetPosition.z) < 0.1f)
        {
            //transform.position = new UnityEngine.Vector3(targetPosition.x, transform.position.y, targetPosition.z);
            isReady = true;
            if (pathToGo.Count > 0)
            {
                Move(pathToGo[0]);
                pathToGo.RemoveAt(0);
            }
        }
        else if (!isReady)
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
        ResetToStartPosition();
        // You can add more functionality here, like stopping the player or changing the path
    }
    private void TeleportXZ(XZPos pos)
    {
        pathToGo.Clear();
        isReady = true;
        currentTilePos = pos;
        UnityEngine.Vector3 startPosition = MapController.XZToPosition(currentTilePos);
        transform.position = new UnityEngine.Vector3(startPosition.x, 5, startPosition.z);
    }
    private void ResetToStartPosition()
    {

        TeleportXZ(MapController.GetStartXZPos());
        UnityEngine.Debug.Log("Player reset to start position at " + MapController.GetStartXZPos().x + ", " + MapController.GetStartXZPos().z);
    }
    public void ArrowHit()
    {
        // Handle the arrow hit logic here
        TakeDamage(1);
        ResetToStartPosition();
    }
    private void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        GameController.GetInstance().LevelFailed();
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            ResetToStartPosition();
            TakeDamage(1);
        }
    }
    public int GetHealth()
    {
        return health;
    }
}
