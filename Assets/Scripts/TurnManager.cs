using UnityEngine;
using System.Collections.Generic;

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

    void Start()
    {
        // 味方全員を取得
        players = FindObjectsByType<PlayerMove>(
            FindObjectsSortMode.None
        );

        // 敵全員を取得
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

        // まだ行動していない味方がいるか確認
        foreach (PlayerMove player in players)
        {
            if (player == null)
                continue;

            if (!player.hasActed)
            {
                return;
            }
        }

        // 全員行動終了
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

        Debug.Log("敵ターン開始！");

        StartNextEnemy();
    }

    // =========================
    // 次の敵を行動させる
    // =========================

    void StartNextEnemy()
    {
        // 全員の行動が終わるまで進める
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

        // 敵全員の行動終了
        StartPlayerTurn();
    }

    // =========================
    // 敵1体の行動終了通知
    // =========================

    public void NotifyEnemyFinished()
    {
        if (currentTurn != Turn.Enemy)
            return;

        StartNextEnemy();
    }

    // =========================
    // 味方ターン開始
    // =========================

    public void StartPlayerTurn()
    {
        currentTurn = Turn.Player;

        Debug.Log("味方ターン開始！");

        // 味方全員の行動回数をリセット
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