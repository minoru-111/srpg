using UnityEngine;

public class GrassSpawner : MonoBehaviour
{
    [Header("草Prefab")]
    public GameObject grassPrefab;

    [Header("マップの外側に広げる範囲")]
    public int extraRange = 5;

    [Header("草の密度")]
    [Range(0f, 1f)]
    public float grassChance = 0.7f;

    [Header("1マスあたりの草の本数")]
    public int grassPerTile = 2;

    [Header("草の大きさ")]
    public float minScale = 0.7f;
    public float maxScale = 1.1f;

    [Header("草の高さ")]
    public float grassHeight = 0f;


    private MapGenerator mapGenerator;


    void Start()
    {
        mapGenerator =
            FindFirstObjectByType<MapGenerator>();


        if (mapGenerator == null)
        {
            Debug.LogError(
                "MapGeneratorが見つかりません。"
            );

            return;
        }


        SpawnGrass();
    }


    void SpawnGrass()
    {
        if (grassPrefab == null)
        {
            Debug.LogError(
                "Grass Prefabが設定されていません。"
            );

            return;
        }


        // ====================================
        // マップより外側まで草を配置
        // ====================================

        int startX =
            -extraRange;

        int endX =
            mapGenerator.width + extraRange;

        int startZ =
            -extraRange;

        int endZ =
            mapGenerator.height + extraRange;


        for (int x = startX;
             x < endX;
             x++)
        {
            for (int z = startZ;
                 z < endZ;
                 z++)
            {
                // ====================================
                // 草を生やすか
                // ====================================

                if (Random.value > grassChance)
                    continue;


                // ====================================
                // 1マスに複数本
                // ====================================

                for (int i = 0;
                     i < grassPerTile;
                     i++)
                {
                    float offsetX =
                        Random.Range(
                            -0.5f,
                            0.5f
                        );

                    float offsetZ =
                        Random.Range(
                            -0.5f,
                            0.5f
                        );


                    Vector3 position =
                        new Vector3(
                            x * mapGenerator.tileSize +
                            offsetX,

                            grassHeight,

                            z * mapGenerator.tileSize +
                            offsetZ
                        );


                    GameObject grass =
                        Instantiate(
                            grassPrefab,
                            position,
                            Quaternion.Euler(
                                0f,
                                Random.Range(
                                    0f,
                                    360f
                                ),
                                0f
                            ),
                            transform
                        );


                    // ====================================
                    // 大きさを少しランダムに
                    // ====================================

                    float scale =
                        Random.Range(
                            minScale,
                            maxScale
                        );


                    grass.transform.localScale =
                        Vector3.one * scale;
                }
            }
        }
    }
}