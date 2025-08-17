using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.IO.Enumeration;
using System.Diagnostics;
using System.Linq;
using Unity.VisualScripting;
using System;
using UnityEngine.Rendering.Universal;

[System.Serializable]
public class GridData
{
    public int[] grid;
    public int rows;
    public int cols;
}

public class MapController : MonoBehaviour
{
    [SerializeField]
    private static MapController _instance;
    private static float tileWidth = 3.2f;
    private static GameObject[][] mapTile;
    private static GameObject player;
    private static GameObject chest;
    private static List<GameObject> enemies = new List<GameObject>();
    private static XZPos startXZPos;
    private static XZPos endXZPos;
    [SerializeField]
    private List<GameObject> prefabs;
    [SerializeField]
    private List<GameObject> obstacles;
    public int[][] mapData;
    private string filename = "Data\\output.json";
    int cnt_knight = 0;
    int cnt_Barbarian = 0;
    void Awake()
    {
        //UpdateMap();
    }
    public void UpdateMap(int level)
    {
        //RunPythonScript(level);
        ClearMapTile();
        //string filePath = Path.Combine(Application.dataPath, filename);
        string filePath = Path.Combine(Application.streamingAssetsPath, $"Maps/lvl_{level}.json");
        if (File.Exists(filePath))
        {
            string jsonData = File.ReadAllText(filePath);
            UnityEngine.Debug.Log(jsonData);
            GridData gridData = JsonUtility.FromJson<GridData>(jsonData);
            UnityEngine.Debug.Log(gridData);
            UnityEngine.Debug.Log(gridData.grid);
            UnityEngine.Debug.Log(gridData.grid[0]);
            UnityEngine.Debug.Log(gridData.grid[0]);
            mapData = To2DArray(gridData.grid, gridData.rows, gridData.cols);
            UnityEngine.Debug.Log(mapData);

            ProcessGrid(mapData);
        }
        else
        {
            UnityEngine.Debug.LogError("JSON file not found at: " + filePath);
        }

    }
    private int[][] To2DArray(int[] array, int rows, int col)
    {
        int[][] result = new int[rows][];
        for (int i = 0; i < rows; i++)
        {
            result[i] = new int[col];
            for (int j = 0; j < col; j++)
            {
                result[i][j] = array[i * col + j];
            }
        }
        return result;
    }
    private void ClearMapTile()
    {
        if (mapTile == null) return;
        for (int i = 0; i < mapTile.Length; i++)
        {
            for (int j = 0; j < mapTile[i].Length; j++)
            {
                if (mapTile[i][j] != null)
                {
                    ObjectPoolManager.ReturnObjectToPool(mapTile[i][j]);
                }
            }
        }
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i] != null)
            {
                ObjectPoolManager.ReturnObjectToPool(enemies[i]);
            }
        }
        enemies = new List<GameObject>();
        mapTile = null;
        ObjectPoolManager.ReturnObjectToPool(player);
        player = null;
        ObjectPoolManager.ReturnObjectToPool(chest);
        chest = null;
    }
    private void ProcessGrid(int[][] map)
    {
        cnt_Barbarian = 0;
        cnt_knight = 0;
        mapTile ??= new GameObject[mapData.Length][];
        for (int i = 0; i < map.Length; ++i)
        {
            mapTile[i] = new GameObject[map[i].Length];
        }
        for (int i = 0; i < map.Length; ++i)
        {
            for (int j = 0; j < map[i].Length; ++j)
            {
                int tmp = map[i][j];
                ProcessTile(i, j, tmp);
            }
        }
        UnityEngine.Debug.Log("Knight: " + cnt_knight);
        UnityEngine.Debug.Log("Barbarian: " + cnt_Barbarian);

    }
    private void ProcessTile(int x, int y, int tmp)
    {

        switch (tmp)
        {
            case 0:
                mapTile[x][y] = ObjectPoolManager.SpawnObject(obstacles[UnityEngine.Random.Range(0, obstacles.Count)], new Vector3(x * tileWidth, 0, y * tileWidth), Quaternion.identity);
                break;
            case 1:
                startXZPos = new XZPos(x, y);
                mapTile[x][y] = ObjectPoolManager.SpawnObject(prefabs[1], new Vector3(x * tileWidth, 0, y * tileWidth), Quaternion.identity);
                player = ObjectPoolManager.SpawnObject(prefabs[2], new Vector3(x * tileWidth, 5, y * tileWidth), Quaternion.identity);
                break;
            case 2:
                endXZPos = new XZPos(x, y);
                chest = ObjectPoolManager.SpawnObject(prefabs[6], new Vector3(x * tileWidth, 1f, y * tileWidth), Quaternion.identity);
                mapTile[x][y] = ObjectPoolManager.SpawnObject(prefabs[1], new Vector3(x * tileWidth, 0, y * tileWidth), Quaternion.identity);
                break;
            case 3:
                mapTile[x][y] = ObjectPoolManager.SpawnObject(prefabs[1], new Vector3(x * tileWidth, 0, y * tileWidth), Quaternion.identity);
                break;
            case 4:
                mapTile[x][y] = ObjectPoolManager.SpawnObject(prefabs[1], new Vector3(x * tileWidth, 0, y * tileWidth), Quaternion.identity);
                enemies.Add(ObjectPoolManager.SpawnObject(prefabs[3], new Vector3(x * tileWidth, 5, y * tileWidth), Quaternion.identity));
                cnt_Barbarian++;
                break;
            case 5:
                mapTile[x][y] = ObjectPoolManager.SpawnObject(prefabs[1], new Vector3(x * tileWidth, 0, y * tileWidth), Quaternion.identity);
                enemies.Add(ObjectPoolManager.SpawnObject(prefabs[4], new Vector3(x * tileWidth, 5, y * tileWidth), Quaternion.identity));
                cnt_knight++;
                break;
            case 6:
                mapTile[x][y] = ObjectPoolManager.SpawnObject(prefabs[0], new Vector3(x * tileWidth, 0, y * tileWidth), Quaternion.identity);
                enemies.Add(ObjectPoolManager.SpawnObject(prefabs[5], new Vector3(x * tileWidth, 5, y * tileWidth), Quaternion.identity));
                break;
            default:
                break;
        }
    }
    private void RunPythonScript(int level)
    {
        int rows = level / 2 + 5;
        int cols = level / 2 + 5;
        int difficult = (level + 4) / 6;
        string pythonExe = "python"; // Or full path to python.exe if needed
        string scriptPath = Path.Combine(Application.dataPath, "../MapGen/MapGen.py");
        string args = $"{rows} {cols} {difficult}";

        ProcessStartInfo start = new ProcessStartInfo();
        start.FileName = pythonExe;
        start.Arguments = $"\"{scriptPath}\" {args}";
        start.UseShellExecute = false;
        start.RedirectStandardOutput = true;
        start.RedirectStandardError = true;
        start.CreateNoWindow = true;

        using (Process process = Process.Start(start))
        {
            string stdout = process.StandardOutput.ReadToEnd();
            string stderr = process.StandardError.ReadToEnd();
            process.WaitForExit();

            UnityEngine.Debug.Log(stdout);
            if (!string.IsNullOrEmpty(stderr))
                UnityEngine.Debug.LogError(stderr);
        }
    }
    public static GameObject GetPlayer()
    {
        return player;
    }
    public static float GetTileWidth()
    {
        return tileWidth;
    }
    public static GameObject GetTile(XZPos pos)
    {
        if (mapTile == null || pos == null || pos.x < 0 || pos.z < 0 || pos.x >= mapTile.Length || pos.z >= mapTile[pos.x].Length)
        {
            return null;
        }
        return mapTile[pos.x][pos.z];
    }
    public static XZPos PositionToXZ(Vector3 position)
    {
        int x = Mathf.FloorToInt((position.x) / tileWidth);
        int z = Mathf.FloorToInt((position.z) / tileWidth);
        return new XZPos(x, z);
    }
    public static Vector3 XZToPosition(XZPos pos)
    {
        return new Vector3(pos.x * tileWidth, 0, pos.z * tileWidth);
    }
    public static XZPos GetStartXZPos()
    {
        if (startXZPos == null)
        {
            UnityEngine.Debug.LogError("Start position not set. Please ensure the map is initialized correctly.");
            return new XZPos(0, 0); // Return a default position if not set
        }
        return new XZPos(startXZPos.x, startXZPos.z);
    }
    public static XZPos GetEndXZPos()
    {
        if (endXZPos == null)
        {
            UnityEngine.Debug.LogError("End position not set. Please ensure the map is initialized correctly.");
            return new XZPos(0, 0); // Return a default position if not set
        }
        return new XZPos(endXZPos.x, endXZPos.z);
    }
    public static List<MoveDirection> GetShortestPath(XZPos curXZPos, XZPos targetXZPos)
    {
        int xDiff = targetXZPos.x - curXZPos.x;
        int zDiff = targetXZPos.z - curXZPos.z;

        List<MoveDirection> path = new List<MoveDirection>();

        while (Math.Abs(xDiff) > 0)
        {
            if (xDiff > 0)
            {
                path.Add(MoveDirection.Right);
                xDiff--;
            }
            else
            {
                path.Add(MoveDirection.Left);
                xDiff++;
            }
        }

        while (Math.Abs(zDiff) > 0)
        {
            if (zDiff > 0)
            {
                path.Add(MoveDirection.Up);
                zDiff--;
            }
            else
            {
                path.Add(MoveDirection.Down);
                zDiff++;
            }
        }

        return path;
    }
    public static MapController GetInstance()
    {
        if (_instance == null)
        {
            _instance = UnityEngine.Object.FindFirstObjectByType<MapController>();
            if (_instance == null)
            {
                GameObject obj = new GameObject("MapController");
                _instance = obj.AddComponent<MapController>();
            }
        }
        return _instance;
    }
    public void DestroyObstacle(StaticObstacleController obstacle)
    {
        if (obstacle != null)
        {
            XZPos pos = PositionToXZ(obstacle.transform.position);
            mapTile[pos.x][pos.z] = null;
            ObjectPoolManager.ReturnObjectToPool(obstacle.gameObject);
            mapTile[pos.x][pos.z] = ObjectPoolManager.SpawnObject(prefabs[1], obstacle.transform.position, Quaternion.identity);
        }
        else
        {
            UnityEngine.Debug.LogWarning("Attempted to destroy a null obstacle.");
        }
    }
    public GameObject[][] GetMapTile()
    {
        return mapTile;
    }
}
