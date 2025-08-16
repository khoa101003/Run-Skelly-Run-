using UnityEngine;

public class PathController : MonoBehaviour, IClickable
{
    [SerializeField]
    private GameObject player;
    private PlayerController playerController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        player = MapController.GetPlayer();
        //Debug.Log("PathController Awake called");
        //Debug.Log("Player GameObject: " + player);
        playerController = player?.GetComponent<PlayerController>();
        if (playerController == null)
        {
            Debug.Log("PlayerController component not found on the player GameObject.");
        }
    }
    public void OnClick()
    {
        if (player == null)
        {
            player = MapController.GetPlayer();
            playerController = player?.GetComponent<PlayerController>();
        }
        // Handle the click event here
        Debug.Log("Path clicked!" + player);

        if (playerController != null)
        {
            // Example: Move the player to the clicked path position
            Vector3 targetPosition = new Vector3(transform.position.x, player.transform.position.y, transform.position.z); // Assuming the path's position is the target
            playerController.SetTargetPosition(targetPosition, gameObject);
            //player.transform.position = targetPosition; // Directly setting position for simplicity
        }
        else
        {
            Debug.LogWarning("PlayerController is not assigned or not found.");
        }
        // You can add more functionality here, like changing the path's appearance or triggering an event
    }
    void Update()
    {
        if (player == null)
        {
            player = MapController.GetPlayer();
            playerController = player?.GetComponent<PlayerController>();
        }
    }
}
