using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public int attackPower = 10;

    // 攻撃できる距離
    public int attackRange = 1;

    private PlayerRange playerRange;
    private TurnManager turnManager;
    private MapGenerator mapGenerator;

    void Start()
    {
        playerRange = GetComponent<PlayerRange>();

        turnManager =
            FindFirstObjectByType<TurnManager>();

        mapGenerator =
            FindFirstObjectByType<MapGenerator>();
    }

    void Update()
    {
        // プレイヤーターン以外は攻撃できない
        if (turnManager != null &&
            turnManager.currentTurn !=
            TurnManager.Turn.Player)
        {
            return;
        }

        // プレイヤーが選択されていない
        if (playerRange == null ||
            !playerRange.IsSelected)
        {
            return;
        }

        // 左クリック
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryAttack();
        }
    }

    void TryAttack()
    {
        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Ray ray =
            Camera.main.ScreenPointToRay(mousePosition);

        if (!Physics.Raycast(
            ray,
            out RaycastHit hit))
        {
            return;
        }

        // 敵を探す
        NPC_HP enemy =
            hit.transform.GetComponent<NPC_HP>();

        if (enemy == null)
        {
            return;
        }

        // プレイヤーのマス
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

        // 敵のマス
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

        // マスの距離
        int distance =
            Mathf.Abs(playerX - enemyX) +
            Mathf.Abs(playerZ - enemyZ);

        // 攻撃範囲外
        if (distance > attackRange)
        {
            Debug.Log("敵が遠すぎます！");
            return;
        }

        // 攻撃！
        enemy.TakeDamage(attackPower);

        NPCKnockback knockback =
    enemy.GetComponent<NPCKnockback>();

if (knockback != null)
{
    knockback.Knockback(transform);
}

        Debug.Log(
            "攻撃！ " +
            attackPower +
            "ダメージ！"
        );

        // 攻撃したので敵ターンへ
        if (turnManager != null)
        {
            turnManager.StartEnemyTurn();
        }
    }
}