
using UnityEngine;
using System.Collections.Generic;

public class NPCController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public int movePower = 3;

    [Header("攻撃")]
    public int attackPower = 20;
    public float attackRange = 1.3f;

    private Transform player;
    private MapGenerator mapGenerator;
    private TurnManager turnManager;

    private int currentX;
    private int currentZ;

    private List<Vector3> movePath =
        new List<Vector3>();

    private int pathIndex = 0;
    private bool isMoving = false;

    void Start()
    {
        mapGenerator =
            FindFirstObjectByType<MapGenerator>();

        turnManager =
            FindFirstObjectByType<TurnManager>();

        if (mapGenerator == null)
        {
            Debug.LogError("MapGeneratorが見つかりません！");
            return;
        }

        player = FindNearestPlayer();

        PlaceRandomly();

        UpdateGridPosition();
    }

    void Update()
    {
        if (isMoving)
        {
            MoveAlongPath();
        }
    }

    // =========================
    // 一番近い味方を探す
    // =========================

    Transform FindNearestPlayer()
    {
        PlayerMove[] players =
            FindObjectsByType<PlayerMove>(
                FindObjectsSortMode.None
            );

        Transform nearest = null;
        int nearestDistance = int.MaxValue;

        foreach (PlayerMove p in players)
        {
            if (p == null)
                continue;

            int x = Mathf.RoundToInt(
                p.transform.position.x / mapGenerator.tileSize
            );

            int z = Mathf.RoundToInt(
                p.transform.position.z / mapGenerator.tileSize
            );

            int distance =
                Mathf.Abs(currentX - x) +
                Mathf.Abs(currentZ - z);

            if (nearest == null || distance < nearestDistance)
            {
                nearest = p.transform;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    // =========================
    // 敵の初期位置
    // =========================

    void PlaceRandomly()
    {
        if (mapGenerator == null)
            return;

        int minimumDistance = 8;

        for (int i = 0; i < 100; i++)
        {
            int randomX =
                Random.Range(0, mapGenerator.width);

            int randomZ =
                Random.Range(0, mapGenerator.height);

            if (!mapGenerator.IsWalkable(randomX, randomZ))
                continue;

            bool occupied = IsPlayerAt(randomX, randomZ);

            if (occupied)
                continue;

            transform.position = new Vector3(
                randomX * mapGenerator.tileSize,
                transform.position.y,
                randomZ * mapGenerator.tileSize
            );

            UpdateGridPosition();

            Transform nearest = FindNearestPlayer();

            if (nearest == null)
                return;

            int playerX = Mathf.RoundToInt(
                nearest.position.x / mapGenerator.tileSize
            );

            int playerZ = Mathf.RoundToInt(
                nearest.position.z / mapGenerator.tileSize
            );

            int distance =
                Mathf.Abs(currentX - playerX) +
                Mathf.Abs(currentZ - playerZ);

            if (distance >= minimumDistance)
                return;
        }
    }

    // =========================
    // プレイヤーがいるマスか
    // =========================

    bool IsPlayerAt(int x, int z)
    {
        PlayerMove[] players =
            FindObjectsByType<PlayerMove>(
                FindObjectsSortMode.None
            );

        foreach (PlayerMove p in players)
        {
            if (p == null)
                continue;

            int px = Mathf.RoundToInt(
                p.transform.position.x / mapGenerator.tileSize
            );

            int pz = Mathf.RoundToInt(
                p.transform.position.z / mapGenerator.tileSize
            );

            if (px == x && pz == z)
                return true;
        }

        return false;
    }

    // =========================
    // 敵ターン開始
    // =========================

    public void StartEnemyTurn()
    {
        if (mapGenerator == null)
        {
            EndEnemyTurn();
            return;
        }

        // 毎ターン、一番近い味方を選び直す
        player = FindNearestPlayer();

        if (player == null)
        {
            EndEnemyTurn();
            return;
        }

        int randomMovePower =
            Random.Range(0, movePower + 1);

        if (randomMovePower == 0)
        {
            AttackIfPossible();
            return;
        }

        int playerX = Mathf.RoundToInt(
            player.position.x / mapGenerator.tileSize
        );

        int playerZ = Mathf.RoundToInt(
            player.position.z / mapGenerator.tileSize
        );

        List<Vector2Int> path =
            FindPath(currentX, currentZ, playerX, playerZ);

        if (path == null)
        {
            AttackIfPossible();
            return;
        }

        movePath.Clear();

        // 最後のプレイヤーのマスには入らない
        int moveCount =
            Mathf.Min(randomMovePower, path.Count - 2);

        for (int i = 1; i <= moveCount; i++)
        {
            Vector2Int tile = path[i];

            if (IsPlayerAt(tile.x, tile.y))
                break;

            Vector3 position = new Vector3(
                tile.x * mapGenerator.tileSize,
                transform.position.y,
                tile.y * mapGenerator.tileSize
            );

            movePath.Add(position);
        }

        if (movePath.Count == 0)
        {
            AttackIfPossible();
            return;
        }

        pathIndex = 0;
        isMoving = true;
    }

    // =========================
    // 敵の移動
    // =========================

    void MoveAlongPath()
    {
        if (pathIndex >= movePath.Count)
        {
            isMoving = false;
            AttackIfPossible();
            return;
        }

        Vector3 target = movePath[pathIndex];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target) < 0.001f)
        {
            transform.position = target;

            UpdateGridPosition();

            pathIndex++;

            if (pathIndex >= movePath.Count)
            {
                movePath.Clear();
                isMoving = false;

                AttackIfPossible();
            }
        }
    }

    // =========================
    // 攻撃
    // =========================

    void AttackIfPossible()
    {
        player = FindNearestPlayer();

        if (player == null)
        {
            EndEnemyTurn();
            return;
        }

        int playerX = Mathf.RoundToInt(
            player.position.x / mapGenerator.tileSize
        );

        int playerZ = Mathf.RoundToInt(
            player.position.z / mapGenerator.tileSize
        );

        int distance =
            Mathf.Abs(currentX - playerX) +
            Mathf.Abs(currentZ - playerZ);

        // 隣接している場合だけ攻撃
        if (distance == 1)
        {
            PlayerHP playerHP =
                player.GetComponent<PlayerHP>();

            if (playerHP != null)
            {
                playerHP.TakeDamage(attackPower);

                // ノックバック処理は呼び出さない
                Debug.Log("敵が味方を攻撃！");
            }
        }

        EndEnemyTurn();
    }

    // =========================
    // 敵1体の行動終了
    // =========================

    void EndEnemyTurn()
    {
        isMoving = false;
        movePath.Clear();

        if (turnManager != null)
        {
            turnManager.NotifyEnemyFinished();
        }
    }

    // =========================
    // 経路探索
    // =========================

    List<Vector2Int> FindPath(
        int startX,
        int startZ,
        int targetX,
        int targetZ)
    {
        Queue<Vector2Int> queue =
            new Queue<Vector2Int>();

        Dictionary<Vector2Int, Vector2Int> cameFrom =
            new Dictionary<Vector2Int, Vector2Int>();

        Vector2Int start =
            new Vector2Int(startX, startZ);

        Vector2Int target =
            new Vector2Int(targetX, targetZ);

        queue.Enqueue(start);
        cameFrom[start] = start;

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

            if (current == target)
                break;

            foreach (Vector2Int direction in directions)
            {
                Vector2Int next = current + direction;

                if (!mapGenerator.IsWalkable(next.x, next.y))
                    continue;

                if (cameFrom.ContainsKey(next))
                    continue;

                // 味方のマスは通らない
                if (IsPlayerAt(next.x, next.y) &&
                    next != target)
                    continue;

                cameFrom[next] = current;
                queue.Enqueue(next);
            }
        }

        if (!cameFrom.ContainsKey(target))
            return null;

        List<Vector2Int> path =
            new List<Vector2Int>();

        Vector2Int currentPosition = target;

        while (currentPosition != start)
        {
            path.Add(currentPosition);
            currentPosition = cameFrom[currentPosition];
        }

        path.Add(start);
        path.Reverse();

        return path;
    }

    // =========================
    // ノックバック後の座標更新
    // =========================

    public void UpdateGridPosition()
    {
        if (mapGenerator == null)
            return;

        currentX = Mathf.RoundToInt(
            transform.position.x / mapGenerator.tileSize
        );

        currentZ = Mathf.RoundToInt(
            transform.position.z / mapGenerator.tileSize
        );
    }
}
