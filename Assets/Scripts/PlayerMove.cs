
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public int movePower = 3;

    private MapGenerator mapGenerator;
    private PlayerRange playerRange;
    private TurnManager turnManager;

    private int currentX = 0;
    private int currentZ = 0;

    private List<Vector3> movePath = new List<Vector3>();

    private int pathIndex = 0;

    // このターンに移動したか
    public bool hasMoved = false;

    // このターンに行動終了したか
    public bool hasActed = false;

    // 移動コマンドを選択中か
    private bool moveCommandActive = false;

    // =========================
    // 開始
    // =========================

    void Start()
    {
        mapGenerator = FindFirstObjectByType<MapGenerator>();
        playerRange = GetComponent<PlayerRange>();
        turnManager = FindFirstObjectByType<TurnManager>();

        if (mapGenerator != null)
        {
            currentX = Mathf.RoundToInt(
                transform.position.x / mapGenerator.tileSize
            );

            currentZ = Mathf.RoundToInt(
                transform.position.z / mapGenerator.tileSize
            );
        }
    }

    // =========================
    // 更新
    // =========================

    void Update()
    {
        if (playerRange == null)
            return;

        // 敵ターンなら操作できない
        if (turnManager != null &&
            turnManager.currentTurn != TurnManager.Turn.Player)
        {
            return;
        }

        // 選択されていなければ操作できない
        if (!playerRange.IsSelected)
            return;

        // 行動終了していたら操作できない
        if (hasActed)
            return;

        // 移動コマンドを選んでいなければ移動できない
        if (!moveCommandActive)
            return;

        // 移動中
        if (movePath.Count > 0)
        {
            MoveAlongPath();
            return;
        }

        // すでに移動していたら移動できない
        if (hasMoved)
            return;

        // マスをクリック
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryMove();
        }
    }

    // =========================
    // 移動コマンド開始
    // =========================

    public void StartMoveCommand()
    {
        if (hasMoved)
            return;

        if (hasActed)
            return;

        moveCommandActive = true;

        if (playerRange != null)
        {
            playerRange.ShowMoveRange();
        }
    }

    // =========================
    // 移動先を決める
    // =========================

    void TryMove()
    {
        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Ray ray =
            Camera.main.ScreenPointToRay(mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;

        Vector3 point = hit.point;

        int targetX =
            Mathf.RoundToInt(
                point.x / mapGenerator.tileSize
            );

        int targetZ =
            Mathf.RoundToInt(
                point.z / mapGenerator.tileSize
            );

        // 歩けないマス
        if (!mapGenerator.IsWalkable(targetX, targetZ))
            return;

        // 敵がいるマスには移動できない
        if (IsEnemyAt(targetX, targetZ))
        {
            Debug.Log("敵がいるマスには移動できません！");
            return;
        }

        // 現在位置
        if (targetX == currentX &&
            targetZ == currentZ)
        {
            return;
        }

        // 経路探索
        List<Vector2Int> path =
            FindPath(
                currentX,
                currentZ,
                targetX,
                targetZ
            );

        if (path == null)
            return;

        // 移動力を超えている
        if (path.Count - 1 > movePower)
            return;

        movePath.Clear();

        for (int i = 1; i < path.Count; i++)
        {
            Vector3 position =
                new Vector3(
                    path[i].x * mapGenerator.tileSize,
                    transform.position.y,
                    path[i].y * mapGenerator.tileSize
                );

            movePath.Add(position);
        }

        pathIndex = 0;
    }

    // =========================
    // 敵がそのマスにいるか
    // =========================

    bool IsEnemyAt(int x, int z)
    {
        NPCController[] enemies =
            FindObjectsByType<NPCController>(
                FindObjectsSortMode.None
            );

        foreach (NPCController enemy in enemies)
        {
            if (enemy == null)
                continue;

            int enemyX =
                Mathf.RoundToInt(
                    enemy.transform.position.x /
                    mapGenerator.tileSize
                );

            int enemyZ =
                Mathf.RoundToInt(
                    enemy.transform.position.z /
                    mapGenerator.tileSize
                );

            if (enemyX == x && enemyZ == z)
                return true;
        }

        return false;
    }

    // =========================
    // 経路に沿って移動
    // =========================

    void MoveAlongPath()
    {
        transform.position =
            Vector3.MoveTowards(
                transform.position,
                movePath[pathIndex],
                moveSpeed * Time.deltaTime
            );

        if (transform.position == movePath[pathIndex])
        {
            currentX =
                Mathf.RoundToInt(
                    movePath[pathIndex].x /
                    mapGenerator.tileSize
                );

            currentZ =
                Mathf.RoundToInt(
                    movePath[pathIndex].z /
                    mapGenerator.tileSize
                );

            pathIndex++;

            // 移動完了
            if (pathIndex >= movePath.Count)
            {
                movePath.Clear();

                // 移動済みにする
                hasMoved = true;

                // まだ行動終了ではない
                hasActed = false;

                // 移動モード終了
                moveCommandActive = false;

                // 移動範囲を消す
                if (playerRange != null)
                {
                    playerRange.ClearMoveRange();
                }

                // 移動後のコマンドを表示
                CommandUI commandUI =
                    FindFirstObjectByType<CommandUI>();

                if (commandUI != null)
                {
                    commandUI.OpenAfterMoveCommand(this);
                }

                Debug.Log(
                    gameObject.name +
                    " が移動しました。"
                );
            }
        }
    }

    // =========================
    // 行動終了
    // =========================

    public void EndAction()
    {
        if (hasActed)
            return;

        moveCommandActive = false;

        hasActed = true;

        if (playerRange != null)
        {
            playerRange.ForceDeselect();
        }

        Debug.Log(
            gameObject.name +
            " の行動終了！"
        );

        if (turnManager != null)
        {
            turnManager.CheckPlayerTurnEnd();
        }
    }

    // =========================
    // 移動キャンセル
    // =========================

    public void CancelMoveCommand()
    {
        moveCommandActive = false;

        movePath.Clear();
        pathIndex = 0;

        if (playerRange != null)
        {
            playerRange.ClearMoveRange();
        }

        Debug.Log("移動コマンドをキャンセルしました");
    }

    // =========================
    // ターン開始時
    // =========================

    public void ResetAction()
    {
        hasMoved = false;
        hasActed = false;

        moveCommandActive = false;

        movePath.Clear();

        pathIndex = 0;
    }

    // =========================
    // ノックバック後など
    // =========================

    public void UpdateGridPosition()
    {
        if (mapGenerator == null)
            return;

        currentX =
            Mathf.RoundToInt(
                transform.position.x /
                mapGenerator.tileSize
            );

        currentZ =
            Mathf.RoundToInt(
                transform.position.z /
                mapGenerator.tileSize
            );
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

                // 歩けないマス
                if (!mapGenerator.IsWalkable(next.x, next.y))
                    continue;

                // すでに調べたマス
                if (cameFrom.ContainsKey(next))
                    continue;

                // 敵がいるマスは経路に含めない
                if (IsEnemyAt(next.x, next.y))
                    continue;

                cameFrom[next] = current;

                queue.Enqueue(next);
            }
        }

        // 道がなかった
        if (!cameFrom.ContainsKey(target))
            return null;

        List<Vector2Int> path =
            new List<Vector2Int>();

        Vector2Int currentPosition = target;

        while (currentPosition != start)
        {
            path.Add(currentPosition);

            currentPosition =
                cameFrom[currentPosition];
        }

        path.Add(start);

        path.Reverse();

        return path;
    }
}
