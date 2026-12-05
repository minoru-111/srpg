using UnityEngine;
using System.Collections.Generic;

public class MapGenerator : MonoBehaviour
{
    public int width = 10;
    public int height = 10;

    public float tileSize = 1.2f;

    public GameObject walkablePrefab;
    public GameObject blockedPrefab;

    // 1 = 行ける
    // 0 = 行けない
    private int[,] mapData;

    void Awake ()
    {
        GenerateValidMap();
    }

    void GenerateValidMap()
    {
        // 最大100回まで作り直す
        for (int attempt = 0; attempt < 100; attempt++)
        {
            GenerateMapData();

            if (IsMapConnected())
            {
                CreateMapObjects();
                return;
            }
        }

        Debug.Log("つながったマップを作れませんでした。");
    }

    // ランダムなマップデータを作る
    void GenerateMapData()
    {
        mapData = new int[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                if (x == 0 && z == 0)
                {
                    mapData[x, z] = 1;
                }
                else
                {
                    mapData[x, z] = Random.value > 0.2f ? 1 : 0;
                }
            }
        }
    }

    // マップが全部つながっているか確認
    bool IsMapConnected()
    {
        bool[,] visited = new bool[width, height];

        Queue<Vector2Int> queue = new Queue<Vector2Int>();

        queue.Enqueue(new Vector2Int(0, 0));
        visited[0, 0] = true;

        int visitedCount = 0;

        Vector2Int[] directions =
        {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1)
        };

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            visitedCount++;

            foreach (Vector2Int direction in directions)
            {
                Vector2Int next = current + direction;

                if (next.x < 0 || next.x >= width ||
                    next.y < 0 || next.y >= height)
                {
                    continue;
                }

                if (visited[next.x, next.y])
                {
                    continue;
                }

                if (mapData[next.x, next.y] == 0)
                {
                    continue;
                }

                visited[next.x, next.y] = true;
                queue.Enqueue(next);
            }
        }

        // 行けるマスの数を数える
        int walkableCount = 0;

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                if (mapData[x, z] == 1)
                {
                    walkableCount++;
                }
            }
        }

        // 全ての行けるマスにたどり着けたらOK
        return visitedCount == walkableCount;
    }

    // マップデータから3Dオブジェクトを作る
    void CreateMapObjects()
    {
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                GameObject prefab;

                if (mapData[x, z] == 1)
                {
                    prefab = walkablePrefab;
                }
                else
                {
                    prefab = blockedPrefab;
                }

                Vector3 position = new Vector3(
                    x * tileSize,
                    0,
                    z * tileSize
                );

                Instantiate(
                    prefab,
                    position,
                    Quaternion.identity,
                    transform
                );
            }
        }
    }

    public bool IsWalkable(int x, int z)
    {
        if (x < 0 || x >= width || z < 0 || z >= height)
        {
            return false;
        }

        return mapData[x, z] == 1;
    }
}