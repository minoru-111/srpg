
using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;

    private Coroutine shakeCoroutine;

    // シェイク開始時の位置
    private Vector3 shakeOrigin;

    void Awake()
    {
        Instance = this;
    }

    public void Shake(float duration, float strength)
    {
        // すでに揺れていたら前の揺れを止める
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);

            transform.localPosition = shakeOrigin;
            shakeCoroutine = null;
        }

        // 今現在の位置を保存する
        // Start時の位置は使わない
        shakeOrigin = transform.localPosition;

        shakeCoroutine = StartCoroutine(
            ShakeCoroutine(duration, strength)
        );
    }

    IEnumerator ShakeCoroutine(
        float duration,
        float strength)
    {
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            float x =
                Random.Range(-1f, 1f) * strength;

            float y =
                Random.Range(-1f, 1f) * strength;

            transform.localPosition =
                shakeOrigin + new Vector3(x, y, 0f);

            yield return null;
        }

        // 揺れ終わったら開始位置に戻す
        transform.localPosition = shakeOrigin;

        shakeCoroutine = null;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
