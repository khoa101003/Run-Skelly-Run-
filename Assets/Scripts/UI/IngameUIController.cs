using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class IngameUIController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject player;
    [SerializeField]
    private TextMeshProUGUI healthUI;
    [SerializeField]
    private TextMeshProUGUI timerUI;
    [SerializeField]
    private TextMeshProUGUI scoreUI;

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            player = MapController.GetPlayer();
            if (player == null) return;
        }

        healthUI.text = "HP: " + player.GetComponent<PlayerController>().GetHealth().ToString();
        timerUI.text = "Time: " + GameController.GetInstance().GetCurrentLevelTime().ToString("F2");
        scoreUI.text = "Score: " + GameController.GetInstance().GetScore().ToString();
    }
}
