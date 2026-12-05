
using UnityEngine;

public class HitEffect : MonoBehaviour
{
    [Header("パーティクル")]
    public GameObject hitEffectPrefab;

    [Header("画面揺れ")]
    public float shakeDuration = 0.15f;
    public float shakePower = 0.3f;

    [Header("ヒットストップ")]
    public float hitStopDuration = 0.08f;

    // 攻撃を受けたときに呼び出す
    public void PlayHitEffect()
    {
        // パーティクルを発生
        if (hitEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                hitEffectPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, 2f);
        }

        // カメラを揺らす
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(
                shakeDuration,
                shakePower
            );
        }

        // ヒットストップ
        if (HitStop.Instance != null)
        {
            HitStop.Instance.Stop(hitStopDuration);
        }
    }
}
