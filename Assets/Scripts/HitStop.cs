
using UnityEngine;
using System.Collections;

public class HitStop : MonoBehaviour
{
    public static HitStop Instance;

    private Coroutine stopCoroutine;

    private float previousTimeScale = 1f;
    private bool isStopping = false;

    void Awake()
    {
        Instance = this;
    }

    public void Stop(float duration)
    {
        // 最初に呼ばれたときだけ元の速度を保存
        if (!isStopping)
        {
            previousTimeScale = Time.timeScale;
            isStopping = true;
        }

        // すでに停止中なら前の処理をやり直す
        if (stopCoroutine != null)
        {
            StopCoroutine(stopCoroutine);
        }

        stopCoroutine = StartCoroutine(
            StopCoroutineRoutine(duration)
        );
    }

    IEnumerator StopCoroutineRoutine(float duration)
    {
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = previousTimeScale;

        isStopping = false;
        stopCoroutine = null;
    }

    void OnDestroy()
    {
        if (stopCoroutine != null)
        {
            StopCoroutine(stopCoroutine);
        }

        if (isStopping)
        {
            Time.timeScale = previousTimeScale;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }
}
