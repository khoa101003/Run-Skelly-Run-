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
    private bool isReady = true;
    private UnityEngine.Vector3 targetPosition;

    void Awake()
    {
        isReady = true;
        rb = GetComponent<Rigidbody>();
    }
    void OnEnable()
    {
        isReady = true;
        pathToGo.Clear();
        StartCoroutine(Start());
        baseTilePos = null;
        currentTilePos = null;
    }
    void OnDisable()
    {
        isReady = true;
        pathToGo.Clear();
        baseTilePos = null;
        currentTilePos = null;
    }
    IEnumerator Start()
    {
        yield return new WaitForSeconds(5f);
        baseTilePos = MapController.PositionToXZ(transform.position);
        currentTilePos = baseTilePos;
        targetPosition = gameObject.transform.position;
        isReady = true;
        StartCoroutine(PickRandomMove());
    }
    IEnumerator PickRandomMove()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            if (currentTilePos != null)
            {

                if (isReady && pathToGo.Count == 0)
                {
                    // Pick a random direction
                    int randomDirection = UnityEngine.Random.Range(0, 7);
                    if (randomDirection >= 4)
                    {
                        // Reset to start position with 1/3 chance
                        MoveToXZ(baseTilePos);
                    }
                    else
                    {
                        int[] dx = { 0, 1, 0, -1 };
                        int[] dz = { 1, 0, -1, 0 };
                        // Move in the chosen direction
                        MoveToXZ(new XZPos(currentTilePos.x + dx[randomDirection], currentTilePos.z + dz[randomDirection]));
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
        if (isReady && pathToGo != null && pathToGo.Count > 0)
        {
            Move(pathToGo[0]);
            pathToGo.RemoveAt(0);
        }

        if (Math.Abs(transform.position.x - targetPosition.x) < 0.2f &&
            Math.Abs(transform.position.z - targetPosition.z) < 0.2f)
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
        isReady = true;
        currentTilePos = pos;
        UnityEngine.Vector3 startPosition = MapController.XZToPosition(currentTilePos);
        transform.position = new UnityEngine.Vector3(startPosition.x, 5, startPosition.z);
    }
    private void ResetToStartPosition()
    {

        TeleportXZ(baseTilePos);
        UnityEngine.Debug.Log("Barbarian reset to start position at " + baseTilePos.x + ", " + baseTilePos.z);
    }
}
