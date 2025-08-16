using TMPro;
using UnityEngine;

public class IngameUIController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject player;
    [SerializeField]
    private TextMeshProUGUI healthUI;
    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            player = MapController.GetPlayer();
            if (player == null) return;
        }

        healthUI.text = "HP: " + player.GetComponent<PlayerController>().GetHealth().ToString();
    }
}
