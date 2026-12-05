using UnityEngine;

public class CommandUI : MonoBehaviour
{
    [Header("コマンドパネル")]
    public GameObject commandPanel;

    [Header("ボタン")]
    public GameObject moveButton;
    public GameObject attackButton;
    public GameObject waitButton;
    public GameObject backButton;

    private PlayerMove selectedPlayer;

    private bool moveCommandMode = false;
    private bool attackCommandMode = false;


    void Start()
    {
        if (commandPanel != null)
        {
            commandPanel.SetActive(false);
        }

        if (backButton != null)
        {
            backButton.SetActive(false);
        }
    }


    // ========================================
    // キャラクター選択時
    // ========================================

    public void OpenCommand(PlayerMove player)
    {
        if (player == null)
            return;

        if (player.hasActed)
            return;

        selectedPlayer = player;

        moveCommandMode = false;
        attackCommandMode = false;


        // 攻撃方向モードを解除
        PlayerMouseDirection direction =
            selectedPlayer.GetComponent<PlayerMouseDirection>();

        if (direction != null)
        {
            direction.StopAttackMode();
        }


        // 攻撃範囲も消す
        PlayerAttackRange attackRange =
            selectedPlayer.GetComponent<PlayerAttackRange>();

        if (attackRange != null)
        {
            attackRange.ClearAttackRange();
        }


        // ボタン表示
        if (moveButton != null)
            moveButton.SetActive(true);

        if (attackButton != null)
            attackButton.SetActive(true);

        if (waitButton != null)
            waitButton.SetActive(true);

        if (backButton != null)
            backButton.SetActive(true);

        if (commandPanel != null)
            commandPanel.SetActive(true);
    }


    // ========================================
    // 移動後のコマンド
    // ========================================

    public void OpenAfterMoveCommand(PlayerMove player)
    {
        if (player == null)
            return;

        if (player.hasActed)
            return;

        selectedPlayer = player;

        moveCommandMode = false;
        attackCommandMode = false;


        // 移動ボタンは消す
        if (moveButton != null)
            moveButton.SetActive(false);

        // 攻撃はできる
        if (attackButton != null)
            attackButton.SetActive(true);

        // 待機もできる
        if (waitButton != null)
            waitButton.SetActive(true);

        // 移動後は戻るボタンを消す
        if (backButton != null)
            backButton.SetActive(false);

        if (commandPanel != null)
            commandPanel.SetActive(true);
    }


    // ========================================
    // 移動
    // ========================================

    public void MoveCommand()
    {
        if (selectedPlayer == null)
            return;

        // すでに移動済みなら何もしない
        if (selectedPlayer.hasMoved)
            return;


        moveCommandMode = true;
        attackCommandMode = false;


        // ボタンを隠す
        if (moveButton != null)
            moveButton.SetActive(false);

        if (attackButton != null)
            attackButton.SetActive(false);

        if (waitButton != null)
            waitButton.SetActive(false);

        // 戻るは表示
        if (backButton != null)
            backButton.SetActive(true);

        if (commandPanel != null)
            commandPanel.SetActive(true);


        // 移動開始
        selectedPlayer.StartMoveCommand();
    }


    // ========================================
    // 攻撃
    // ========================================

    public void AttackCommand()
    {
        if (selectedPlayer == null)
            return;


        moveCommandMode = false;
        attackCommandMode = true;


        // ボタンを隠す
        if (moveButton != null)
            moveButton.SetActive(false);

        if (attackButton != null)
            attackButton.SetActive(false);

        if (waitButton != null)
            waitButton.SetActive(false);

        // 戻るは表示
        if (backButton != null)
            backButton.SetActive(true);

        if (commandPanel != null)
            commandPanel.SetActive(true);


        // ====================================
        // マウスで攻撃方向を決める
        // ====================================

        PlayerMouseDirection direction =
            selectedPlayer.GetComponent<PlayerMouseDirection>();

        if (direction != null)
        {
            direction.StartAttackMode();
        }


        // ====================================
        // 攻撃範囲を表示
        // ====================================

        PlayerAttackRange attackRange =
            selectedPlayer.GetComponent<PlayerAttackRange>();

        if (attackRange != null)
        {
            attackRange.ShowAttackRange();
        }


        Debug.Log(
            selectedPlayer.gameObject.name +
            "：攻撃モード開始"
        );
    }


    // ========================================
    // 待機
    // ========================================

    public void WaitCommand()
    {
        if (selectedPlayer == null)
            return;


        // 攻撃方向モード解除
        PlayerMouseDirection direction =
            selectedPlayer.GetComponent<PlayerMouseDirection>();

        if (direction != null)
        {
            direction.StopAttackMode();
        }


        // 攻撃範囲を消す
        PlayerAttackRange attackRange =
            selectedPlayer.GetComponent<PlayerAttackRange>();

        if (attackRange != null)
        {
            attackRange.ClearAttackRange();
        }


        // UIを閉じる
        if (commandPanel != null)
            commandPanel.SetActive(false);


        // 行動終了
        selectedPlayer.EndAction();


        selectedPlayer = null;

        moveCommandMode = false;
        attackCommandMode = false;
    }


    // ========================================
    // 戻る
    // ========================================

    public void BackCommand()
    {
        if (selectedPlayer == null)
            return;


        // ====================================
        // 攻撃モード中
        // ====================================

        if (attackCommandMode)
        {
            // 攻撃方向モード解除
            PlayerMouseDirection direction =
                selectedPlayer.GetComponent<PlayerMouseDirection>();

            if (direction != null)
            {
                direction.StopAttackMode();
            }


            // 攻撃範囲を消す
            PlayerAttackRange attackRange =
                selectedPlayer.GetComponent<PlayerAttackRange>();

            if (attackRange != null)
            {
                attackRange.ClearAttackRange();
            }


            attackCommandMode = false;


            // すでに移動している場合
            if (selectedPlayer.hasMoved)
            {
                OpenAfterMoveCommand(selectedPlayer);
            }
            else
            {
                // まだ移動していない場合
                OpenCommand(selectedPlayer);
            }

            return;
        }


        // ====================================
        // 移動モード中
        // ====================================

        if (moveCommandMode)
        {
            selectedPlayer.CancelMoveCommand();

            moveCommandMode = false;

            OpenCommand(selectedPlayer);

            return;
        }


        // ====================================
        // 通常のコマンド画面
        // ====================================

        PlayerRange range =
            selectedPlayer.GetComponent<PlayerRange>();

        if (range != null)
        {
            range.ForceDeselect();
        }


        PlayerMouseDirection playerDirection =
            selectedPlayer.GetComponent<PlayerMouseDirection>();

        if (playerDirection != null)
        {
            playerDirection.StopAttackMode();
        }


        PlayerAttackRange playerAttackRange =
            selectedPlayer.GetComponent<PlayerAttackRange>();

        if (playerAttackRange != null)
        {
            playerAttackRange.ClearAttackRange();
        }


        selectedPlayer = null;


        if (commandPanel != null)
            commandPanel.SetActive(false);


        moveCommandMode = false;
        attackCommandMode = false;
    }


    // ========================================
    // コマンドUIを閉じる
    // ========================================

    public void CloseCommand()
    {
        if (selectedPlayer != null)
        {
            PlayerMouseDirection direction =
                selectedPlayer.GetComponent<PlayerMouseDirection>();

            if (direction != null)
            {
                direction.StopAttackMode();
            }


            PlayerAttackRange attackRange =
                selectedPlayer.GetComponent<PlayerAttackRange>();

            if (attackRange != null)
            {
                attackRange.ClearAttackRange();
            }
        }


        selectedPlayer = null;

        moveCommandMode = false;
        attackCommandMode = false;


        if (commandPanel != null)
            commandPanel.SetActive(false);
    }
}