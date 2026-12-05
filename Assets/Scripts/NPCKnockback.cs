
using UnityEngine;
using System.Collections;

public class NPCKnockback : MonoBehaviour
{
    // ノックバック設定
    public int knockbackPower = 2;
    public float knockbackTime = 0.15f;

    // 攻撃演出
    public GameObject hitEffectPrefab;

    private MapGenerator mapGenerator;
    private NPCController npcController;

    private bool isKnockingBack = false;

    void Start()
    {
        mapGenerator =
            FindFirstObjectByType<MapGenerator>();

        npcController =
            GetComponent<NPCController>();
    }

    // =========================
    // 攻撃演出だけ再生
    // =========================

    public void PlayHitEffect()
    {
        // 画面揺れ
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(0.12f, 0.12f);
        }

        // 火花
        if (hitEffectPrefab != null)
        {
            GameObject effect =
                Instantiate(
                    hitEffectPrefab,
                    transform.position,
                    Quaternion.identity
                );

            Destroy(effect, 1f);
        }

        // ヒットストップ
        if (HitStop.Instance != null)
        {
            HitStop.Instance.Stop(0.08f);
        }
    }

    // =========================
    // ノックバック開始
    // =========================

    public void Knockback(Transform attacker)
    {
        if (isKnockingBack)
            return;

        if (attacker == null ||
            mapGenerator == null)
        {
            return;
        }

        PlayHitEffect();

        StartCoroutine(
            KnockbackAnimation(attacker)
        );
    }

    // =========================
    // ノックバックアニメーション
    // =========================

    IEnumerator KnockbackAnimation(
        Transform attacker)
    {
        isKnockingBack = true;

        int enemyX =
            Mathf.RoundToInt(
                transform.position.x /
                mapGenerator.tileSize
            );

        int enemyZ =
            Mathf.RoundToInt(
                transform.position.z /
                mapGenerator.tileSize
            );

        int attackerX =
            Mathf.RoundToInt(
                attacker.position.x /
                mapGenerator.tileSize
            );

        int attackerZ =
            Mathf.RoundToInt(
                attacker.position.z /
                mapGenerator.tileSize
            );

        int directionX = enemyX - attackerX;
        int directionZ = enemyZ - attackerZ;

        // 縦横どちらか一方向にする
        if (Mathf.Abs(directionX) >
            Mathf.Abs(directionZ))
        {
            directionX = directionX > 0 ? 1 : -1;
            directionZ = 0;
        }
        else
        {
            directionZ = directionZ > 0 ? 1 : -1;
            directionX = 0;
        }

        if (HitStop.Instance != null)
        {
            HitStop.Instance.Stop(0.08f);
        }

        int currentX = enemyX;
        int currentZ = enemyZ;

        for (int i = 0; i < knockbackPower; i++)
        {
            int nextX = currentX + directionX;
            int nextZ = currentZ + directionZ;

            if (!mapGenerator.IsWalkable(nextX, nextZ))
                break;

            // 攻撃者の場所には入らない
            if (nextX == attackerX &&
                nextZ == attackerZ)
            {
                break;
            }

            // 他のNPCがいたら停止
            if (IsOtherNPCAt(nextX, nextZ))
                break;

            Vector3 startPosition = transform.position;

            Vector3 targetPosition = new Vector3(
                nextX * mapGenerator.tileSize,
                transform.position.y,
                nextZ * mapGenerator.tileSize
            );

            float timer = 0f;

            while (timer < knockbackTime)
            {
                timer += Time.deltaTime;

                float t = timer / knockbackTime;

                t = Mathf.Sin(t * Mathf.PI * 0.5f);

                transform.position = Vector3.Lerp(
                    startPosition,
                    targetPosition,
                    t
                );

                yield return null;
            }

            transform.position = targetPosition;

            currentX = nextX;
            currentZ = nextZ;
        }

        if (npcController != null)
        {
            npcController.UpdateGridPosition();
        }

        isKnockingBack = false;
    }

    // =========================
    // 他のNPCがいるか確認
    // =========================

    bool IsOtherNPCAt(int x, int z)
    {
        NPCController[] npcs =
            FindObjectsByType<NPCController>(
                FindObjectsSortMode.None
            );

        foreach (NPCController npc in npcs)
        {
            if (npc.gameObject == gameObject)
                continue;

            int npcX = Mathf.RoundToInt(
                npc.transform.position.x /
                mapGenerator.tileSize
            );

            int npcZ = Mathf.RoundToInt(
                npc.transform.position.z /
                mapGenerator.tileSize
            );

            if (npcX == x && npcZ == z)
                return true;
        }

        return false;
    }
}
