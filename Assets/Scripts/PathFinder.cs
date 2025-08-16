using UnityEngine;
using System.Collections.Generic;

public class PathFinder : MonoBehaviour
{
    private static GameObject[][] mapTile; //Don't modify just use it data, ok?????

    public static List<MoveDirection> FindValidPath(XZPos start, XZPos target)
    {

        mapTile = MapController.GetInstance().GetMapTile();
        if (mapTile == null)
        {
            Debug.LogError("Map tile data is not initialized.");
            return new List<MoveDirection>();
        }

        if (mapTile == null || start == null || target == null)
            return new List<MoveDirection>();

        var openSet = new PriorityQueue<XZPos>();
        var cameFrom = new Dictionary<XZPos, XZPos>();
        var gScore = new Dictionary<XZPos, int>();
        var fScore = new Dictionary<XZPos, int>();

        openSet.Enqueue(start, 0);
        gScore[start] = 0;
        fScore[start] = Heuristic(start, target);

        while (openSet.Count > 0)
        {
            XZPos current = openSet.Dequeue();

            if (current.Equals(target))
                return ReconstructPath(cameFrom, current);

            foreach (XZPos neighbor in GetNeighbors(current))
            {
                if (!IsWalkable(neighbor)) continue;

                int tentative_gScore = gScore[current] + 1;
                if (!gScore.ContainsKey(neighbor) || tentative_gScore < gScore[neighbor])
                {
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentative_gScore;
                    fScore[neighbor] = tentative_gScore + Heuristic(neighbor, target);
                    if (!openSet.Contains(neighbor))
                        openSet.Enqueue(neighbor, fScore[neighbor]);
                }
            }
        }
        return new List<MoveDirection>(); // No path found
    }

    private static int Heuristic(XZPos a, XZPos b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.z - b.z); // Manhattan distance
    }

    private static IEnumerable<XZPos> GetNeighbors(XZPos pos)
    {
        int[] dx = { 1, -1, 0, 0 };
        int[] dz = { 0, 0, 1, -1 };
        for (int i = 0; i < 4; i++)
        {
            int nx = pos.x + dx[i];
            int nz = pos.z + dz[i];
            if (nx >= 0 && nz >= 0 && nx < mapTile.Length && nz < mapTile[0].Length)
                yield return new XZPos(nx, nz);
        }
    }

    private static bool IsWalkable(XZPos pos)
    {
        return mapTile[pos.x][pos.z].gameObject.CompareTag("Path");
    }

    private static List<MoveDirection> ReconstructPath(Dictionary<XZPos, XZPos> cameFrom, XZPos current)
    {
        List<MoveDirection> path = new List<MoveDirection>();
        while (cameFrom.ContainsKey(current))
        {
            XZPos prev = cameFrom[current];
            if (current.x > prev.x) path.Add(MoveDirection.Right);
            else if (current.x < prev.x) path.Add(MoveDirection.Left);
            else if (current.z > prev.z) path.Add(MoveDirection.Up);
            else if (current.z < prev.z) path.Add(MoveDirection.Down);
            current = prev;
        }
        path.Reverse();
        return path;
    }

    // Simple priority queue for A*
    private class PriorityQueue<T>
    {
        private List<KeyValuePair<T, int>> elements = new List<KeyValuePair<T, int>>();
        public int Count => elements.Count;
        public void Enqueue(T item, int priority)
        {
            elements.Add(new KeyValuePair<T, int>(item, priority));
        }
        public T Dequeue()
        {
            int bestIndex = 0;
            for (int i = 1; i < elements.Count; i++)
            {
                if (elements[i].Value < elements[bestIndex].Value)
                    bestIndex = i;
            }
            T bestItem = elements[bestIndex].Key;
            elements.RemoveAt(bestIndex);
            return bestItem;
        }
        public bool Contains(T item)
        {
            foreach (var element in elements)
                if (EqualityComparer<T>.Default.Equals(element.Key, item))
                    return true;
            return false;
        }
    }
}
