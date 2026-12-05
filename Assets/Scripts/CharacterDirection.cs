using UnityEngine;

public class CharacterDirection : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    // 4方向の画像
    public Sprite upLeftSprite;
    public Sprite upRightSprite;
    public Sprite downRightSprite;
    public Sprite downLeftSprite;

    private Vector3 lastPosition;

    void Start()
    {
        // SpriteRendererを自動で探す
        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponent<SpriteRenderer>();
        }

        lastPosition =
            transform.position;
    }

    void Update()
    {
        // 前のフレームからどちらに動いたか
        Vector3 movement =
            transform.position -
            lastPosition;

        // ほとんど動いていない
        if (movement.sqrMagnitude > 0.000001f)
        {
            ChangeDirection(movement);
        }

        lastPosition =
            transform.position;
    }

    void ChangeDirection(Vector3 movement)
    {
        float x =
            movement.x;

        float z =
            movement.z;

        // =========================
        // X方向に移動
        // =========================

        if (Mathf.Abs(x) > Mathf.Abs(z))
        {
            if (x > 0)
            {
                // 右へ
                spriteRenderer.sprite =
                    upRightSprite;
            }
            else
            {
                // 左へ
                spriteRenderer.sprite =
                    downLeftSprite;
            }
        }

        // =========================
        // Z方向に移動
        // =========================

        else
        {
            if (z > 0)
            {
                // 上へ
                spriteRenderer.sprite =
                    upLeftSprite;
            }
            else
            {
                // 下へ
                spriteRenderer.sprite =
                    downRightSprite;
            }
        }
    }
}