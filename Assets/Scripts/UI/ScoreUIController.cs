using UnityEngine;

public class ScoreUIController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private TMPro.TextMeshProUGUI scoreText;

    [SerializeField]
    private TMPro.TextMeshProUGUI highScoreText;

    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Score: " + GameController.GetInstance().GetScore();
        highScoreText.text = "High Score: " + GameController.GetInstance().GetHighScore();
    }
}
