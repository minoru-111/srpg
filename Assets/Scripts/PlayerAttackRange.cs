
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerAttackRange : MonoBehaviour
{
    [Header("攻撃範囲")]
    public GameObject attackRangePrefab;

    [Header("攻撃力")]
    public int attackPower = 20;

    private MapGenerator mapGenerator;
    private PlayerMouseDirection playerDirection;

    private List<GameObject> rangeObjects =
        new List<GameObject>();

    private bool isShowing = false;

    private string lastDirection = "";

    void Start()
    {
        mapGenerator =
            FindFirstObjectByType<MapGenerator>();

        playerDirection =
            GetComponent<PlayerMouseDirection>();
    }

    void Update()
    {
        if (!isShowing)
            return;

        if (Mouse.current == null)
            return;

        // キャラクターの向きが変わったか確認
        if (playerDirection != null)
        {
            string currentDirection =
                playerDirection.CurrentDirection.ToString();

            if (currentDirection != lastDirection)
            {
                lastDirection = currentDirection;
                CreateRange();
            }
        }

        // 敵クリック
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryAttackEnemy();
        }
    }

    // 攻撃範囲を表示
    public void ShowAttackRange()
    {
        isShowing = true;

        if (playerDirection != null)
        {
            lastDirection =
                playerDirection.CurrentDirection.ToString();
        }
        else
        {
            lastDirection = "Down";
        }

        CreateRange();
    }

    // 攻撃範囲を作る
    void CreateRange()
    {
        ClearObjects();

        if (mapGenerator == null)
            return;

        if (playerDirection == null)
        {
            playerDirection =
                GetComponent<PlayerMouseDirection>();
        }

        int currentX =
            Mathf.RoundToInt(
                transform.position.x /
                mapGenerator.tileSize
            );

        int currentZ =
            Mathf.RoundToInt(
                transform.position.z /
                mapGenerator.tileSize
            );

        // 現在の方向
        string directionName = "Down";

        if (playerDirection != null)
        {
            directionName =
                playerDirection.CurrentDirection.ToString();
        }

        Vector2Int forward =
            GetForwardDirection(directionName);

        // 1マス目
        CreateRangeObject(
            currentX + forward.x,
            currentZ + forward.y
        );

        // 2マス目
        Vector2Int second = forward * 2;

        // 左
        CreateRangeObject(
            currentX + second.x - GetSideX(forward),
            currentZ + second.y - GetSideZ(forward)
        );

        // 中央
        CreateRangeObject(
            currentX + second.x,
            currentZ + second.y
        );

        // 右
        CreateRangeObject(
            currentX + second.x + GetSideX(forward),
            currentZ + second.y + GetSideZ(forward)
        );
    }

    // 攻撃範囲のマスを作る
    void CreateRangeObject(int x, int z)
    {
        if (!mapGenerator.IsWalkable(x, z))
            return;

        Vector3 worldPosition =
            new Vector3(
                x * mapGenerator.tileSize,
                0.22f,
                z * mapGenerator.tileSize
            );

        GameObject rangeObject =
            Instantiate(
                attackRangePrefab,
                worldPosition,
                Quaternion.identity
            );

        rangeObjects.Add(rangeObject);
    }

    // 攻撃方向
    Vector2Int GetForwardDirection(string direction)
    {
        switch (direction)
        {
            case "Up":
                return new Vector2Int(0, 1);

            case "Down":
                return new Vector2Int(0, -1);

            case "Left":
                return new Vector2Int(-1, 0);

            case "Right":
                return new Vector2Int(1, 0);
        }

        return new Vector2Int(0, -1);
    }

    // 横方向
    int GetSideX(Vector2Int forward)
    {
        return -forward.y;
    }

    int GetSideZ(Vector2Int forward)
    {
        return forward.x;
    }

    // 敵をクリックして攻撃
    void TryAttackEnemy()
    {
        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Ray ray =
            Camera.main.ScreenPointToRay(mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;

        // NPC_HPを取得
        NPC_HP enemy =
            hit.transform.GetComponent<NPC_HP>();

        // 子オブジェクトをクリックした場合
        if (enemy == null)
        {
            enemy =
                hit.transform.GetComponentInParent<NPC_HP>();
        }

        if (enemy == null)
            return;

        // 攻撃範囲内か確認
        if (!IsEnemyInAttackRange(enemy.transform))
        {
            Debug.Log("その敵は攻撃範囲外です。");
            return;
        }

        // ダメージ
        enemy.TakeDamage(attackPower);

        // ヒット演出
        HitEffect hitEffect =
            enemy.GetComponent<HitEffect>();

        if (hitEffect != null)
        {
            hitEffect.PlayHitEffect();
        }

        Debug.Log(
            enemy.gameObject.name +
            " に " +
            attackPower +
            " ダメージ！"
        );

        // 攻撃範囲を消す
        ClearAttackRange();

        // 攻撃方向モード終了
        if (playerDirection != null)
        {
            playerDirection.StopAttackMode();
        }

        // プレイヤーの行動終了
        PlayerMove playerMove =
            GetComponent<PlayerMove>();

        if (playerMove != null)
        {
            playerMove.EndAction();
        }

        // コマンドUIを閉じる
        CommandUI commandUI =
            FindFirstObjectByType<CommandUI>();

        if (commandUI != null)
        {
            commandUI.CloseCommand();
        }
    }

    // 敵が攻撃範囲内か確認
    bool IsEnemyInAttackRange(Transform enemy)
    {
        int enemyX =
            Mathf.RoundToInt(
                enemy.position.x /
                mapGenerator.tileSize
            );

        int enemyZ =
            Mathf.RoundToInt(
                enemy.position.z /
                mapGenerator.tileSize
            );

        int playerX =
            Mathf.RoundToInt(
                transform.position.x /
                mapGenerator.tileSize
            );

        int playerZ =
            Mathf.RoundToInt(
                transform.position.z /
                mapGenerator.tileSize
            );

        string directionName = "Down";

        if (playerDirection != null)
        {
            directionName =
                playerDirection.CurrentDirection.ToString();
        }

        Vector2Int forward =
            GetForwardDirection(directionName);

        // 1マス前
        if (
            enemyX == playerX + forward.x &&
            enemyZ == playerZ + forward.y
        )
        {
            return true;
        }

        // 2マス前
        Vector2Int second = forward * 2;

        int sideX = GetSideX(forward);
        int sideZ = GetSideZ(forward);

        // 左
        if (
            enemyX == playerX + second.x - sideX &&
            enemyZ == playerZ + second.y - sideZ
        )
        {
            return true;
        }

        // 中央
        if (
            enemyX == playerX + second.x &&
            enemyZ == playerZ + second.y
        )
        {
            return true;
        }

        // 右
        if (
            enemyX == playerX + second.x + sideX &&
            enemyZ == playerZ + second.y + sideZ
        )
        {
            return true;
        }

        return false;
    }

    // 攻撃範囲を消す
    public void ClearAttackRange()
    {
        isShowing = false;
        ClearObjects();
    }

    // 攻撃範囲オブジェクトだけ消す
    void ClearObjects()
    {
        foreach (GameObject obj in rangeObjects)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        rangeObjects.Clear();
    }
}
