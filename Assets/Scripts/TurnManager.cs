
using UnityEngine;
using System.Collections;

public class TurnManager : MonoBehaviour
{
    public enum Turn
    {
        Player,
        Enemy
    }

    public Turn currentTurn = Turn.Player;

    private PlayerMove[] players;
    private NPCController[] enemies;

    private int currentEnemyIndex = 0;

    private bool attackPhaseStarted = false;

    void Start()
    {
        players = FindObjectsByType<PlayerMove>(
            FindObjectsSortMode.None
        );

        enemies = FindObjectsByType<NPCController>(
            FindObjectsSortMode.None
        );

        Debug.Log("味方ターン開始！");
    }

    // =========================
    // 味方の行動終了チェック
    // =========================

    public void CheckPlayerTurnEnd()
    {
        if (currentTurn != Turn.Player)
            return;

        if (players == null || players.Length == 0)
            return;

        foreach (PlayerMove player in players)
        {
            if (player == null)
                continue;

            if (!player.hasActed)
                return;
        }

        StartEnemyTurn();
    }

    // =========================
    // 敵ターン開始
    // =========================

    public void StartEnemyTurn()
    {
        if (currentTurn == Turn.Enemy)
            return;

        currentTurn = Turn.Enemy;

        currentEnemyIndex = 0;
        attackPhaseStarted = false;

        // 敵を最新の状態で取得
        enemies = FindObjectsByType<NPCController>(
            FindObjectsSortMode.None
        );

        Debug.Log("敵の移動フェーズ開始！");

        StartNextEnemyMovement();
    }

    // =========================
    // 次の敵を移動させる
    // =========================

    void StartNextEnemyMovement()
    {
        while (enemies != null &&
               currentEnemyIndex < enemies.Length)
        {
            NPCController enemy =
                enemies[currentEnemyIndex];

            currentEnemyIndex++;

            if (enemy == null)
                continue;

            enemy.StartEnemyTurn();
            return;
        }

        // 全員の移動が終了
        Debug.Log("敵全員の移動完了！");

        StartCoroutine(WaitThenStartAttackPhase());
    }

    // =========================
    // 1秒停止して攻撃フェーズへ
    // =========================

    IEnumerator WaitThenStartAttackPhase()
    {
        if (attackPhaseStarted)
            yield break;

        attackPhaseStarted = true;

        Debug.Log("敵の攻撃準備中...");

        yield return new WaitForSeconds(1f);

        Debug.Log("敵の攻撃フェーズ開始！");

        currentEnemyIndex = 0;

        StartNextEnemyAttack();
    }

    // =========================
    // 次の敵を攻撃させる
    // =========================

    void StartNextEnemyAttack()
    {
        while (enemies != null &&
               currentEnemyIndex < enemies.Length)
        {
            NPCController enemy =
                enemies[currentEnemyIndex];

            currentEnemyIndex++;

            if (enemy == null)
                continue;

            enemy.StartEnemyAttack();
            return;
        }

        // 全員の攻撃終了
        Debug.Log("敵全員の行動終了！");

        StartPlayerTurn();
    }

    // =========================
    // 敵の移動終了通知
    // =========================

    public void NotifyEnemyMoveFinished()
    {
        if (currentTurn != Turn.Enemy)
            return;

        if (attackPhaseStarted)
            return;

        StartNextEnemyMovement();
    }

    // =========================
    // 敵の攻撃終了通知
    // =========================

    public void NotifyEnemyAttackFinished()
    {
        if (currentTurn != Turn.Enemy)
            return;

        if (!attackPhaseStarted)
            return;

        StartNextEnemyAttack();
    }

    // =========================
    // 味方ターン開始
    // =========================

    public void StartPlayerTurn()
    {
        currentTurn = Turn.Player;

        Debug.Log("味方ターン開始！");

        if (players != null)
        {
            foreach (PlayerMove player in players)
            {
                if (player != null)
                {
                    player.ResetAction();
                }
            }
        }
    }
}
