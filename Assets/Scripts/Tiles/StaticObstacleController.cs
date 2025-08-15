using UnityEngine;

public class StaticObstacleController : MonoBehaviour, IClickable
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnClick()
    {
        // Handle the click event here
        Debug.Log("Static obstacle clicked!");
        // You can add more functionality here, like changing the obstacle's appearance or triggering an event
    }
}
