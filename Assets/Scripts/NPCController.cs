
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NPCController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public int movePower = 3;

    [Header("攻撃")]
    public int attackPower = 20;
    public float attackRange = 1.3f;

    [Header("攻撃ジャンプ")]
    public float attackJumpHeight = 1.5f;
    public float attackJumpDuration = 0.4f;

    private Transform player;
    private MapGenerator mapGenerator;
    private TurnManager turnManager;
    private CameraController cameraController;

    private int currentX;
    private int currentZ;

    private List<Vector3> movePath =
        new List<Vector3>();

    private int pathIndex = 0;
    private bool isMoving = false;
    private bool isAttacking = false;

    void Start()
    {
        mapGenerator =
            FindFirstObjectByType<MapGenerator>();

        turnManager =
            FindFirstObjectByType<TurnManager>();

        cameraController =
            FindFirstObjectByType<CameraController>();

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

            if (nearest == null ||
                distance < nearestDistance)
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

            if (IsPlayerAt(randomX, randomZ))
                continue;

            if (IsEnemyAt(randomX, randomZ))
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

        Debug.LogWarning("敵の初期位置を決められませんでした。");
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
    // ほかの敵がいるマスか
    // =========================

    bool IsEnemyAt(int x, int z)
    {
        NPCController[] enemies =
            FindObjectsByType<NPCController>(
                FindObjectsSortMode.None
            );

        foreach (NPCController enemy in enemies)
        {
            if (enemy == null || enemy == this)
                continue;

            int enemyX = Mathf.RoundToInt(
                enemy.transform.position.x / mapGenerator.tileSize
            );

            int enemyZ = Mathf.RoundToInt(
                enemy.transform.position.z / mapGenerator.tileSize
            );

            if (enemyX == x && enemyZ == z)
                return true;

            if (enemy.isMoving)
            {
                for (int i = enemy.pathIndex;
                     i < enemy.movePath.Count;
                     i++)
                {
                    int pathX = Mathf.RoundToInt(
                        enemy.movePath[i].x / mapGenerator.tileSize
                    );

                    int pathZ = Mathf.RoundToInt(
                        enemy.movePath[i].z / mapGenerator.tileSize
                    );

                    if (pathX == x && pathZ == z)
                        return true;
                }
            }
        }

        return false;
    }

    // =========================
    // 敵ターン開始・移動
    // =========================

    public void StartEnemyTurn()
    {
        if (mapGenerator == null)
        {
            NotifyMoveFinished();
            return;
        }

        player = FindNearestPlayer();

        if (player == null)
        {
            NotifyMoveFinished();
            return;
        }

        int randomMovePower =
            Random.Range(0, movePower + 1);

        if (randomMovePower == 0)
        {
            NotifyMoveFinished();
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
            NotifyMoveFinished();
            return;
        }

        movePath.Clear();

        // プレイヤーのマスには入らない
        int moveCount =
            Mathf.Min(randomMovePower, path.Count - 2);

        for (int i = 1; i <= moveCount; i++)
        {
            Vector2Int tile = path[i];

            if (IsPlayerAt(tile.x, tile.y))
                break;

            if (IsEnemyAt(tile.x, tile.y))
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
            NotifyMoveFinished();
            return;
        }

        pathIndex = 0;

        // カメラに敵の追跡を開始させる
        if (cameraController != null)
        {
            cameraController.StartEnemyMove(transform);
        }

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
            NotifyMoveFinished();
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

                NotifyMoveFinished();
            }
        }
    }

    // =========================
    // 移動終了を通知
    // =========================

    void NotifyMoveFinished()
    {
        isMoving = false;
        movePath.Clear();

        // カメラの敵追跡を終了
        if (cameraController != null)
        {
            cameraController.EndEnemyMove();
        }

        if (turnManager != null)
        {
            turnManager.NotifyEnemyMoveFinished();
        }
    }

    // =========================
    // 攻撃フェーズ開始
    // =========================

    public void StartEnemyAttack()
    {
        if (isAttacking)
            return;

        player = FindNearestPlayer();

        if (player == null)
        {
            NotifyAttackFinished();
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

        // 前後左右の隣接マスだけ攻撃可能
        if (distance != 1)
        {
            NotifyAttackFinished();
            return;
        }

        StartCoroutine(AttackJump());
    }

    // =========================
    // 攻撃ジャンプ演出
    // =========================

    IEnumerator AttackJump()
    {
        isAttacking = true;

        Vector3 originalPosition = transform.position;

        Vector3 targetPosition = player.position;

        float halfDuration = attackJumpDuration / 2f;

        // プレイヤーのマスへジャンプ
        float elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / halfDuration
            );

            Vector3 position =
                Vector3.Lerp(
                    originalPosition,
                    targetPosition,
                    t
                );

            position.y +=
                Mathf.Sin(t * Mathf.PI) *
                attackJumpHeight;

            transform.position = position;

            yield return null;
        }

        // プレイヤーのマスに到着
        transform.position = targetPosition;

        // 着地時にダメージ
        if (player != null)
        {
            PlayerHP playerHP =
                player.GetComponent<PlayerHP>();

            if (playerHP != null)
            {
                playerHP.TakeDamage(attackPower);

                // カメラシェイク
                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.Shake(
                        0.15f,
                        0.3f
                    );
                }

                Debug.Log("敵が味方を攻撃！");
            }
        }

        // 元のマスへ戻る
        elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / halfDuration
            );

            Vector3 position =
                Vector3.Lerp(
                    targetPosition,
                    originalPosition,
                    t
                );

            position.y +=
                Mathf.Sin(t * Mathf.PI) *
                attackJumpHeight;

            transform.position = position;

            yield return null;
        }

        // 元の位置に正確に戻す
        transform.position = originalPosition;

        isAttacking = false;

        NotifyAttackFinished();
    }

    // =========================
    // 攻撃終了を通知
    // =========================

    void NotifyAttackFinished()
    {
        isAttacking = false;

        if (turnManager != null)
        {
            turnManager.NotifyEnemyAttackFinished();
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

                // ほかの敵のマスは通らない
                if (IsEnemyAt(next.x, next.y))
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
