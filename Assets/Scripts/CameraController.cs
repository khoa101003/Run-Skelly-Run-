using UnityEngine;

public class CameraController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void FitPerspectiveCameraToMap(int rows, int cols)
    {
        float tileSize = 3.2f;
        float mapWidth = cols * tileSize;
        float mapHeight = rows * tileSize;
        Vector3 center = new Vector3((cols - 1) * tileSize / 2f, 0, (rows - 1) * tileSize / 2f);

        float cameraAngle = 45f; // degrees
        float aspect = Camera.main.aspect;
        float fov = Camera.main.fieldOfView;

        // Calculate required distance from center to fit map height
        float halfMapDiagonal = Mathf.Sqrt(mapWidth * mapWidth + mapHeight * mapHeight) / 2f;
        float distance = halfMapDiagonal / Mathf.Tan(Mathf.Deg2Rad * fov / 2f);

        // Set camera position and rotation
        Camera.main.transform.position = center + new Vector3(0, distance / 2, -distance * 0.6f);
        Camera.main.transform.LookAt(center);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
