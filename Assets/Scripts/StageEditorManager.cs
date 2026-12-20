
using UnityEngine;
using UnityEngine.InputSystem;

public class StageEditorManager : MonoBehaviour
{
    public enum EditMode
    {
        Walkable,
        Unwalkable,
        Obstacle,
        Enemy,
        Player,
        Erase
    }

    [Header("マップ設定")]
    public int width = 25;
    public int height = 25;
    public float tileSize = 1f;

    [Header("敵の設定")]
    public int maxEnemies = 10;

    [Header("地面の色")]
    public Color walkableColor = new Color(0.35f, 0.55f, 0.35f);
    public Color unwalkableColor = new Color(0.65f, 0.2f, 0.2f);

    [Header("マウスの色")]
    public float hoverBrightness = 0.45f;

    private GameObject[,] tiles;
    private Renderer[,] tileRenderers;
    private bool[,] walkable;

    private GameObject[,] obstacles;
    private GameObject[,] enemies;

    private GameObject playerObject;

    private GameObject hoveredTile;

    private EditMode currentMode = EditMode.Walkable;

    private bool isPainting;
    private bool paintState;
    private bool paintStateInitialized;

    private int enemyCount = 0;

    void Start()
    {
        CreateGrid();
    }

    void Update()
    {
        HandleTileInput();
    }

    void CreateGrid()
    {
        tiles = new GameObject[width, height];
        tileRenderers = new Renderer[width, height];
        walkable = new bool[width, height];

        obstacles = new GameObject[width, height];
        enemies = new GameObject[width, height];

        float startX = -(width - 1) * tileSize / 2f;
        float startZ = -(height - 1) * tileSize / 2f;

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                GameObject tile =
                    GameObject.CreatePrimitive(PrimitiveType.Cube);

                tile.name = "Tile_" + x + "_" + z;

                tile.transform.position = new Vector3(
                    startX + x * tileSize,
                    0f,
                    startZ + z * tileSize
                );

                tile.transform.localScale = new Vector3(
                    tileSize * 0.95f,
                    0.1f,
                    tileSize * 0.95f
                );

                tile.transform.SetParent(transform);

                tiles[x, z] = tile;
                tileRenderers[x, z] = tile.GetComponent<Renderer>();

                walkable[x, z] = true;

                UpdateTileColor(x, z);
            }
        }
    }

    void HandleTileInput()
    {
        if (Mouse.current == null)
            return;

        Camera cam = Camera.main;

        if (cam == null)
            return;

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Ray ray = cam.ScreenPointToRay(mousePosition);

        RaycastHit hit;

        GameObject currentTile = null;

        int x = -1;
        int z = -1;

        // 画面上部の操作パネルをクリックした場合は無視
        if (mousePosition.y > 65)
        {
            if (Physics.Raycast(ray, out hit))
            {
                GameObject obj = hit.collider.gameObject;

                if (obj.transform.parent == transform)
                {
                    currentTile = obj;

                    string[] parts = obj.name.Split('_');

                    x = int.Parse(parts[1]);
                    z = int.Parse(parts[2]);
                }
            }
        }

        UpdateHover(currentTile);

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (currentTile != null)
            {
                if (currentMode == EditMode.Walkable ||
                    currentMode == EditMode.Unwalkable)
                {
                    isPainting = true;
                    paintStateInitialized = false;
                }
                else
                {
                    PlaceObject(x, z);
                }
            }
        }

        if (Mouse.current.leftButton.isPressed &&
            isPainting &&
            currentTile != null)
        {
            if (!paintStateInitialized)
            {
                paintState =
                    currentMode == EditMode.Walkable;

                paintStateInitialized = true;
            }

            SetTileState(x, z, paintState);
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isPainting = false;
            paintStateInitialized = false;
        }
    }

    void PlaceObject(int x, int z)
    {
        if (currentMode == EditMode.Walkable)
        {
            SetTileState(x, z, true);
            return;
        }

        if (currentMode == EditMode.Unwalkable)
        {
            SetTileState(x, z, false);
            return;
        }

        if (currentMode == EditMode.Erase)
        {
            RemoveObject(x, z);
            return;
        }

        // オブジェクトを置けるのは移動可能なマスだけ
        if (!walkable[x, z])
            return;

        if (obstacles[x, z] != null ||
            enemies[x, z] != null)
            return;

        if (playerObject != null &&
            playerObject.transform.position.x ==
            tiles[x, z].transform.position.x &&
            playerObject.transform.position.z ==
            tiles[x, z].transform.position.z)
            return;

        if (currentMode == EditMode.Obstacle)
        {
            obstacles[x, z] = CreateMarker(
                PrimitiveType.Cube,
                x,
                z,
                new Color(0.35f, 0.35f, 0.35f)
            );
        }

        if (currentMode == EditMode.Enemy)
        {
            if (enemyCount >= maxEnemies)
            {
                Debug.Log("敵の配置上限です！");
                return;
            }

            enemies[x, z] = CreateMarker(
                PrimitiveType.Sphere,
                x,
                z,
                Color.red
            );

            enemyCount++;

            Debug.Log("敵を配置しました。現在：" + enemyCount);
        }

        if (currentMode == EditMode.Player)
        {
            if (playerObject != null)
                Destroy(playerObject);

            playerObject = CreateMarker(
                PrimitiveType.Sphere,
                x,
                z,
                new Color(0.2f, 0.5f, 1f)
            );

            Debug.Log("プレイヤーの位置を変更しました。");
        }
    }

    GameObject CreateMarker(
        PrimitiveType type,
        int x,
        int z,
        Color color)
    {
        GameObject marker =
            GameObject.CreatePrimitive(type);

        marker.name = "PlacedObject";

        Vector3 tilePosition =
            tiles[x, z].transform.position;

        marker.transform.position = new Vector3(
            tilePosition.x,
            0.65f,
            tilePosition.z
        );

        marker.transform.localScale =
            type == PrimitiveType.Sphere
            ? Vector3.one * 0.55f
            : new Vector3(0.65f, 1f, 0.65f);

        marker.transform.SetParent(transform);

        Renderer renderer = marker.GetComponent<Renderer>();
        renderer.material.color = color;

        // マーカーが地面へのクリックを邪魔しないようにする
        Collider col = marker.GetComponent<Collider>();

        if (col != null)
            col.enabled = false;

        return marker;
    }

    void RemoveObject(int x, int z)
    {
        if (obstacles[x, z] != null)
        {
            Destroy(obstacles[x, z]);
            obstacles[x, z] = null;
        }

        if (enemies[x, z] != null)
        {
            Destroy(enemies[x, z]);
            enemies[x, z] = null;
            enemyCount--;
        }

        if (playerObject != null)
        {
            Vector3 pos = tiles[x, z].transform.position;
            Vector3 playerPos = playerObject.transform.position;

            if (Mathf.Abs(pos.x - playerPos.x) < 0.01f &&
                Mathf.Abs(pos.z - playerPos.z) < 0.01f)
            {
                Destroy(playerObject);
                playerObject = null;
            }
        }
    }

    void SetTileState(int x, int z, bool state)
    {
        // オブジェクトがある場所は地形変更しない
        if (obstacles[x, z] != null ||
            enemies[x, z] != null)
            return;

        if (walkable[x, z] == state)
            return;

        walkable[x, z] = state;
        UpdateTileColor(x, z);
    }



void UpdateHover(GameObject currentTile)
{
    // 前のマスを元の色に戻す
    if (hoveredTile != null)
    {
        string[] parts = hoveredTile.name.Split('_');

        int x = int.Parse(parts[1]);
        int z = int.Parse(parts[2]);

        UpdateTileColor(x, z);
    }

    hoveredTile = currentTile;

    // マウスがマスの上にない場合
    if (hoveredTile == null)
        return;

    string[] newParts = hoveredTile.name.Split('_');

    int newX = int.Parse(newParts[1]);
    int newZ = int.Parse(newParts[2]);

    // 現在のマスを少し明るくする
    Color baseColor = walkable[newX, newZ]
        ? walkableColor
        : unwalkableColor;

    tileRenderers[newX, newZ].material.color =
        Color.Lerp(baseColor, Color.white, hoverBrightness);
}



    void UpdateTileColor(int x, int z)
    {
        Color color =
            walkable[x, z] ? walkableColor : unwalkableColor;

        if (hoveredTile == tiles[x, z])
        {
            color = Color.Lerp(
                color,
                Color.white,
                hoverBrightness
            );
        }

        tileRenderers[x, z].material.color = color;
    }

    public bool IsWalkable(int x, int z)
    {
        if (x < 0 || x >= width ||
            z < 0 || z >= height)
            return false;

        return walkable[x, z] &&
               obstacles[x, z] == null;
    }

    void OnGUI()
    {
        GUILayout.BeginArea(
            new Rect(10, 10, 650, 55),
            GUI.skin.box
        );

        GUILayout.BeginHorizontal();

        if (GUILayout.Button("地面", GUILayout.Width(75)))
            currentMode = EditMode.Walkable;

        if (GUILayout.Button("通行不可", GUILayout.Width(85)))
            currentMode = EditMode.Unwalkable;

        if (GUILayout.Button("障害物", GUILayout.Width(75)))
            currentMode = EditMode.Obstacle;

        if (GUILayout.Button("敵", GUILayout.Width(55)))
            currentMode = EditMode.Enemy;

        if (GUILayout.Button("プレイヤー", GUILayout.Width(90)))
            currentMode = EditMode.Player;

        if (GUILayout.Button("消去", GUILayout.Width(55)))
            currentMode = EditMode.Erase;

        GUILayout.EndHorizontal();

        GUILayout.Label(
            "敵：" + enemyCount + " / " + maxEnemies +
            "　現在のモード：" + currentMode
        );

        GUILayout.EndArea();
    }
}
