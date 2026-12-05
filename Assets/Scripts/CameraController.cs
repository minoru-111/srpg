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


    void Start()
    {
        mapGenerator =
            FindFirstObjectByType<MapGenerator>();


        // ====================================
        // カメラの向き
        // ====================================

        Vector3 diagonalDirection =
            new Vector3(-1f, 0f, -1f).normalized;


        // ====================================
        // マップの中心
        // ====================================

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
                new Vector3(
                    centerX,
                    0f,
                    centerZ
                );
        }
        else
        {
            mapCenter =
                new Vector3(
                    4.5f,
                    0f,
                    4.5f
                );
        }


        // ====================================
        // 一番近いキャラクターを探す
        // ====================================

        PlayerMove[] players =
            FindObjectsByType<PlayerMove>(
                FindObjectsSortMode.None
            );


        Transform nearestPlayer = null;

        float nearestDistance =
            Mathf.Infinity;


        foreach (PlayerMove player in players)
        {
            if (player == null)
                continue;


            float currentDistance =
                Vector3.Distance(
                    mapCenter,
                    player.transform.position
                );


            if (currentDistance <
                nearestDistance)
            {
                nearestDistance =
                    currentDistance;

                nearestPlayer =
                    player.transform;
            }
        }


        // ====================================
        // 初期カメラの中心を決める
        // ====================================

        Vector3 startCenter;


        if (nearestPlayer != null)
        {
            // 一番近いキャラクターを見る
            startCenter =
                nearestPlayer.position;

            startCenter.y = 0f;
        }
        else
        {
            // キャラクターが見つからなかった場合
            // マップ中央を見る
            startCenter =
                mapCenter;
        }


        // ====================================
        // 通常時のカメラ位置
        // ====================================

        normalPosition =
            startCenter +
            diagonalDirection *
            distance;

        normalPosition.y =
            height;


        transform.position =
            normalPosition;


        // ====================================
        // 初期カメラの向き
        // ====================================

        transform.LookAt(startCenter);


        normalRotation =
            transform.rotation;
    }


    void Update()
    {
        // ====================================
        // キャラクターを見ている
        // ====================================

        if (focusing)
        {
            FocusCamera();

            return;
        }


        // ====================================
        // 通常時
        // ====================================

        MoveCamera();
    }


    // ========================================
    // 矢印キーでカメラ移動
    // ========================================

    void MoveCamera()
    {
        if (Keyboard.current == null)
            return;


        Vector3 move =
            Vector3.zero;


        // ====================================
        // カメラの右方向
        // ====================================

        Vector3 cameraRight =
            transform.right;

        cameraRight.y = 0f;
        cameraRight.Normalize();


        // ====================================
        // カメラの前方向
        // ====================================

        Vector3 cameraForward =
            transform.forward;

        cameraForward.y = 0f;
        cameraForward.Normalize();


        // ====================================
        // 矢印キー
        // ====================================

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            move -= cameraRight;
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            move += cameraRight;
        }

        if (Keyboard.current.upArrowKey.isPressed)
        {
            move += cameraForward;
        }

        if (Keyboard.current.downArrowKey.isPressed)
        {
            move -= cameraForward;
        }


        // ====================================
        // カメラ移動
        // ====================================

        if (move != Vector3.zero)
        {
            move.Normalize();

            normalPosition +=
                move *
                cameraMoveSpeed *
                Time.deltaTime;
        }


        // ====================================
        // カメラの移動範囲
        // ====================================

        if (mapGenerator != null)
        {
            float minX =
                -cameraMoveLimit;

            float maxX =
                (mapGenerator.width - 1) *
                mapGenerator.tileSize +
                cameraMoveLimit;

            float minZ =
                -cameraMoveLimit;

            float maxZ =
                (mapGenerator.height - 1) *
                mapGenerator.tileSize +
                cameraMoveLimit;


            normalPosition.x =
                Mathf.Clamp(
                    normalPosition.x,
                    minX,
                    maxX
                );

            normalPosition.z =
                Mathf.Clamp(
                    normalPosition.z,
                    minZ,
                    maxZ
                );
        }


        // ====================================
        // カメラを移動
        // ====================================

        transform.position =
            Vector3.Lerp(
                transform.position,
                normalPosition,
                cameraMoveSpeed *
                Time.deltaTime
            );


        // ====================================
        // カメラの角度は固定
        // ====================================

        transform.rotation =
            Quaternion.Lerp(
                transform.rotation,
                normalRotation,
                cameraMoveSpeed *
                Time.deltaTime
            );
    }


    // ========================================
    // キャラクターにズーム
    // ========================================

    void FocusCamera()
    {
        if (target == null)
        {
            focusing = false;
            return;
        }


        Vector3 focusDirection =
            new Vector3(
                -1f,
                0f,
                -1f
            ).normalized;


        Vector3 focusPosition =
            target.position +
            focusDirection *
            focusDistance;


        focusPosition.y =
            target.position.y +
            focusHeight;


        // ====================================
        // ズーム
        // ====================================

        transform.position =
            Vector3.Lerp(
                transform.position,
                focusPosition,
                focusSpeed *
                Time.deltaTime
            );


        // ====================================
        // キャラクターを見る
        // ====================================

        Quaternion targetRotation =
            Quaternion.LookRotation(
                target.position -
                transform.position
            );


        transform.rotation =
            Quaternion.Lerp(
                transform.rotation,
                targetRotation,
                focusSpeed *
                Time.deltaTime
            );
    }


    // ========================================
    // キャラクターにズーム開始
    // ========================================

    public void FocusOn(Transform character)
    {
        if (character == null)
            return;


        target =
            character;

        focusing = true;
    }


    // ========================================
    // 通常カメラに戻る
    // ========================================

    public void ReturnToMap()
    {
        focusing = false;

        target = null;


        transform.rotation =
            normalRotation;
    }
}