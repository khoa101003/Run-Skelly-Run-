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
}

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private float moveSpeed = 5f;
    [SerializeField]
    private Rigidbody rb;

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
    public void SetTargetPosition(UnityEngine.Vector3 direction)
    {
        XZPos targetXZPos = MapController.PositionToXZ(direction);
        pathToGo = MapController.GetShortestPath(currentTilePos, targetXZPos);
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

    }
    private void MoveDown()
    {
        isReady = false;
        currentTilePos.z -= 1;
        targetPosition = MapController.XZToPosition(currentTilePos);
    }
    private void MoveLeft()
    {
        isReady = false;
        currentTilePos.x -= 1;
        targetPosition = MapController.XZToPosition(currentTilePos);
    }
    private void MoveRight()
    {
        isReady = false;
        currentTilePos.x += 1;
        targetPosition = MapController.XZToPosition(currentTilePos);
    }
    // Update is called once per frame
    void Update()
    {
        if (currentTilePos == null)
        {
            currentTilePos = MapController.GetStartXZPos();
        }
        if (isReady && pathToGo.Count > 0)
        {
            Move(pathToGo[0]);
            pathToGo.RemoveAt(0);
        }

        if (Math.Abs(transform.position.x - targetPosition.x) < 0.1f &&
            Math.Abs(transform.position.z - targetPosition.z) < 0.1f)
        {
            transform.position = new UnityEngine.Vector3(targetPosition.x, transform.position.y, targetPosition.z);
            isReady = true;
            if (pathToGo.Count > 0)
            {
                Move(pathToGo[0]);
                pathToGo.RemoveAt(0);
            }
        }
        else if (!isReady)
        {
            rb.MovePosition(UnityEngine.Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime));
        }
    }
}
