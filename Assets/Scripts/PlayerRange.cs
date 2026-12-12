
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerRange : MonoBehaviour
{
    public GameObject moveRangePrefab;
    public int movePower = 3;

    private MapGenerator mapGenerator;
    private PlayerMove playerMove;
    private CommandUI commandUI;

    private List<GameObject> rangeObjects =
        new List<GameObject>();

    private TurnDisplay turnDisplay;
    private CharacterPortrait characterPortrait;

    public bool IsSelected { get; private set; } = false;

    void Start()
    {
        mapGenerator =
            FindFirstObjectByType<MapGenerator>();

        playerMove =
            GetComponent<PlayerMove>();

        commandUI =
            FindFirstObjectByType<CommandUI>();

        turnDisplay =
            FindFirstObjectByType<TurnDisplay>();

        characterPortrait =
            GetComponent<CharacterPortrait>();
    }

    void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            CheckPlayerClick();
        }
    }

    // =========================
    // キャラクリック
    // =========================

    void CheckPlayerClick()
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

        if (hit.transform == transform)
        {
            Select();
        }
    }

    // =========================
    // 選択
    // =========================

    void Select()
    {
        PlayerRange[] players =
            FindObjectsByType<PlayerRange>(
                FindObjectsSortMode.None
            );

        foreach (PlayerRange player in players)
        {
            if (player != this &&
                player.IsSelected)
            {
                return;
            }
        }

        if (playerMove != null &&
            playerMove.hasActed)
        {
            return;
        }

        IsSelected = true;

        // キャラクターのアイコンを表示
        if (turnDisplay != null &&
            characterPortrait != null)
        {
            turnDisplay.ShowCharacter(characterPortrait);
        }

        // カメラをキャラへ
        CameraController camera =
            FindFirstObjectByType<CameraController>();

        if (camera != null)
        {
            camera.FocusOn(transform);
        }

        // コマンドUIを開く
        if (commandUI != null)
        {
            commandUI.OpenCommand(playerMove);
        }
    }

    // =========================
    // 選択解除
    // =========================

    public void ForceDeselect()
    {
        IsSelected = false;

        ClearMoveRange();

        // キャラクターアイコンを消す
        if (turnDisplay != null)
        {
            turnDisplay.HideCharacter();
        }

        CameraController camera =
            FindFirstObjectByType<CameraController>();

        if (camera != null)
        {
            camera.ReturnToMap();
        }
    }

    // =========================
    // 移動範囲表示
    // =========================

    public void ShowMoveRange()
    {
        ClearMoveRange();

        if (playerMove == null)
        {
            playerMove =
                GetComponent<PlayerMove>();
        }

        if (playerMove != null &&
            playerMove.hasMoved)
        {
            return;
        }

        if (playerMove != null &&
            playerMove.hasActed)
        {
            return;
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

        Queue<Vector3Int> queue =
            new Queue<Vector3Int>();

        Dictionary<Vector3Int, int> distances =
            new Dictionary<Vector3Int, int>();

        Vector3Int start =
            new Vector3Int(
                currentX,
                0,
                currentZ
            );

        queue.Enqueue(start);
        distances[start] = 0;

        Vector3Int[] directions =
        {
            new Vector3Int(1, 0, 0),
            new Vector3Int(-1, 0, 0),
            new Vector3Int(0, 0, 1),
            new Vector3Int(0, 0, -1)
        };

        while (queue.Count > 0)
        {
            Vector3Int current =
                queue.Dequeue();

            int currentDistance =
                distances[current];

            foreach (
                Vector3Int direction
                in directions)
            {
                Vector3Int next =
                    current + direction;

                if (distances.ContainsKey(next))
                    continue;

                if (!mapGenerator.IsWalkable(
                    next.x,
                    next.z))
                {
                    continue;
                }

                int nextDistance =
                    currentDistance + 1;

                if (nextDistance > movePower)
                    continue;

                distances[next] =
                    nextDistance;

                queue.Enqueue(next);
            }
        }

        foreach (
            Vector3Int position
            in distances.Keys)
        {
            if (position == start)
                continue;

            Vector3 worldPosition =
                new Vector3(
                    position.x *
                        mapGenerator.tileSize,

                    0.22f,

                    position.z *
                        mapGenerator.tileSize
                );

            GameObject rangeObject =
                Instantiate(
                    moveRangePrefab,
                    worldPosition,
                    Quaternion.identity
                );

            rangeObjects.Add(rangeObject);
        }
    }

    // =========================
    // 移動範囲削除
    // =========================

    public void ClearMoveRange()
    {
        foreach (
            GameObject obj
            in rangeObjects)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        rangeObjects.Clear();
    }
}
