
using UnityEngine;
using System.Collections;

public class PlayerKnockback : MonoBehaviour
{
    public int knockbackPower = 2;
    public float knockbackTime = 0.15f;

    public GameObject hitEffectPrefab;

    private MapGenerator mapGenerator;
    private bool isKnockingBack = false;

    void Start()
    {
        mapGenerator =
            FindFirstObjectByType<MapGenerator>();
    }

    // =========================
    // 攻撃演出だけ再生
    // =========================

    public void PlayHitEffect()
    {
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

        // 画面揺れ
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(
                0.15f,
                0.3f
            );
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

        int directionX = playerX - attackerX;
        int directionZ = playerZ - attackerZ;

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

        int currentX = playerX;
        int currentZ = playerZ;

        for (int i = 0; i < knockbackPower; i++)
        {
            int nextX = currentX + directionX;
            int nextZ = currentZ + directionZ;

            if (!mapGenerator.IsWalkable(nextX, nextZ))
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
                timer += Time.unscaledDeltaTime;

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

        PlayerMove playerMove =
            GetComponent<PlayerMove>();

        if (playerMove != null)
        {
            playerMove.UpdateGridPosition();
        }

        PlayerRange playerRange =
            GetComponent<PlayerRange>();

        if (playerRange != null &&
            playerRange.IsSelected)
        {
            playerRange.ShowMoveRange();
        }

        isKnockingBack = false;
    }
}
