using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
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
