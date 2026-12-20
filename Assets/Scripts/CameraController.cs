
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("通常時のカメラ")]
    public float distance = 7f;
    public float height = 5.5f;

    [Header("キャラクターをクリックした時")]
    public float focusDistance = 3.5f;
    public float focusHeight = 3f;

    [Header("敵の移動中")]
    public float enemyFocusDistance = 5.5f;
    public float enemyFocusHeight = 4.5f;

    [Header("カメラ移動")]
    public float cameraMoveSpeed = 5f;

    [Header("ズーム速度")]
    public float focusSpeed = 6f;

    [Header("カメラ移動範囲")]
    public float cameraMoveLimit = 5f;

    private MapGenerator mapGenerator;

    private Vector3 normalPosition;
    private Quaternion normalRotation;

    private bool focusing = false;
    private Transform target;

    // 敵移動中のカメラ制御
    private bool enemyMoving = false;
    private Transform enemyTarget;

    void Start()
    {
        mapGenerator =
            FindFirstObjectByType<MapGenerator>();

        Vector3 diagonalDirection =
            new Vector3(-1f, 0f, -1f).normalized;

        Vector3 mapCenter;

        if (mapGenerator != null)
        {
            float centerX =
                (mapGenerator.width - 1) *
                mapGenerator.tileSize / 2f;

            float centerZ =
                (mapGenerator.height - 1) *
                mapGenerator.tileSize / 2f;

            mapCenter =
                new Vector3(centerX, 0f, centerZ);
        }
        else
        {
            mapCenter = new Vector3(4.5f, 0f, 4.5f);
        }

        PlayerMove[] players =
            FindObjectsByType<PlayerMove>(
                FindObjectsSortMode.None
            );

        Transform nearestPlayer = null;
        float nearestDistance = Mathf.Infinity;

        foreach (PlayerMove player in players)
        {
            if (player == null)
                continue;

            float currentDistance =
                Vector3.Distance(
                    mapCenter,
                    player.transform.position
                );

            if (currentDistance < nearestDistance)
            {
                nearestDistance = currentDistance;
                nearestPlayer = player.transform;
            }
        }

        Vector3 startCenter;

        if (nearestPlayer != null)
        {
            startCenter = nearestPlayer.position;
            startCenter.y = 0f;
        }
        else
        {
            startCenter = mapCenter;
        }

        normalPosition =
            startCenter +
            diagonalDirection * distance;

        normalPosition.y = height;

        transform.position = normalPosition;
        transform.LookAt(startCenter);

        normalRotation = transform.rotation;
    }

    void Update()
    {
        // 敵が移動中なら敵を追いかける
        if (enemyMoving)
        {
            FocusEnemyCamera();
            return;
        }

        if (focusing)
        {
            FocusCamera();
            return;
        }

        MoveCamera();
    }

    // ========================================
    // 矢印キーでカメラ移動
    // ========================================

    void MoveCamera()
    {
        if (Keyboard.current == null)
            return;

        Vector3 move = Vector3.zero;

        Vector3 cameraRight = transform.right;
        cameraRight.y = 0f;
        cameraRight.Normalize();

        Vector3 cameraForward = transform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();

        if (Keyboard.current.leftArrowKey.isPressed)
            move -= cameraRight;

        if (Keyboard.current.rightArrowKey.isPressed)
            move += cameraRight;

        if (Keyboard.current.upArrowKey.isPressed)
            move += cameraForward;

        if (Keyboard.current.downArrowKey.isPressed)
            move -= cameraForward;

        if (move != Vector3.zero)
        {
            move.Normalize();

            normalPosition +=
                move * cameraMoveSpeed * Time.deltaTime;
        }

        if (mapGenerator != null)
        {
            float minX = -cameraMoveLimit;

            float maxX =
                (mapGenerator.width - 1) *
                mapGenerator.tileSize +
                cameraMoveLimit;

            float minZ = -cameraMoveLimit;

            float maxZ =
                (mapGenerator.height - 1) *
                mapGenerator.tileSize +
                cameraMoveLimit;

            normalPosition.x =
                Mathf.Clamp(normalPosition.x, minX, maxX);

            normalPosition.z =
                Mathf.Clamp(normalPosition.z, minZ, maxZ);
        }

        transform.position =
            Vector3.Lerp(
                transform.position,
                normalPosition,
                cameraMoveSpeed * Time.deltaTime
            );

        transform.rotation =
            Quaternion.Lerp(
                transform.rotation,
                normalRotation,
                cameraMoveSpeed * Time.deltaTime
            );
    }

    // ========================================
    // プレイヤーをクリックした時のズーム
    // ========================================

    void FocusCamera()
    {
        if (target == null)
        {
            focusing = false;
            return;
        }

        Vector3 focusDirection =
            new Vector3(-1f, 0f, -1f).normalized;

        Vector3 focusPosition =
            target.position +
            focusDirection * focusDistance;

        focusPosition.y =
            target.position.y + focusHeight;

        transform.position =
            Vector3.Lerp(
                transform.position,
                focusPosition,
                focusSpeed * Time.deltaTime
            );

        Quaternion targetRotation =
            Quaternion.LookRotation(
                target.position - transform.position
            );

        transform.rotation =
            Quaternion.Lerp(
                transform.rotation,
                targetRotation,
                focusSpeed * Time.deltaTime
            );
    }

    // ========================================
    // 敵移動中のズーム
    // ========================================

    void FocusEnemyCamera()
    {
        if (enemyTarget == null)
        {
            enemyMoving = false;
            return;
        }

        Vector3 focusDirection =
            new Vector3(-1f, 0f, -1f).normalized;

        Vector3 focusPosition =
            enemyTarget.position +
            focusDirection * enemyFocusDistance;

        focusPosition.y =
            enemyTarget.position.y + enemyFocusHeight;

        transform.position =
            Vector3.Lerp(
                transform.position,
                focusPosition,
                focusSpeed * Time.deltaTime
            );

        Quaternion targetRotation =
            Quaternion.LookRotation(
                enemyTarget.position - transform.position
            );

        transform.rotation =
            Quaternion.Lerp(
                transform.rotation,
                targetRotation,
                focusSpeed * Time.deltaTime
            );
    }

    // ========================================
    // プレイヤーにズーム開始
    // ========================================

    public void FocusOn(Transform character)
    {
        if (character == null)
            return;

        target = character;
        focusing = true;
    }

    // ========================================
    // 敵の移動開始
    // ========================================

    public void StartEnemyMove(Transform enemy)
    {
        if (enemy == null)
            return;

        enemyTarget = enemy;
        enemyMoving = true;
    }

    // ========================================
    // 敵の移動終了
    // ========================================

    public void EndEnemyMove()
    {
        enemyMoving = false;
        enemyTarget = null;
    }

    // ========================================
    // 通常カメラに戻る
    // ========================================

    public void ReturnToMap()
    {
        focusing = false;
        enemyMoving = false;

        target = null;
        enemyTarget = null;

        transform.rotation = normalRotation;
    }
}
