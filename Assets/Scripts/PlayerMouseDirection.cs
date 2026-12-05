using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMouseDirection : MonoBehaviour
{
    [Header("上方向の絵")]
    public Sprite upSprite;

    [Header("下方向の絵")]
    public Sprite downSprite;

    [Header("左方向の絵")]
    public Sprite leftSprite;

    [Header("右方向の絵")]
    public Sprite rightSprite;

    private SpriteRenderer spriteRenderer;
    private Camera mainCamera;

    private bool attackMode = false;

    // ★ 現在の向き
    public Direction CurrentDirection { get; private set; }

    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }

    void Start()
    {
        spriteRenderer =
            GetComponent<SpriteRenderer>();

        mainCamera = Camera.main;

        // 最初は下向き
        CurrentDirection = Direction.Down;
    }

    void Update()
    {
        if (!attackMode)
            return;

        if (Mouse.current == null)
            return;

        if (mainCamera == null)
            mainCamera = Camera.main;

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Ray ray =
            mainCamera.ScreenPointToRay(
                mousePosition
            );

        Plane plane =
            new Plane(
                Vector3.up,
                transform.position
            );

        if (!plane.Raycast(
            ray,
            out float distance))
        {
            return;
        }

        Vector3 mouseWorldPosition =
            ray.GetPoint(distance);

        Vector3 direction =
            mouseWorldPosition -
            transform.position;

        direction.y = 0f;

        if (direction.magnitude < 0.05f)
            return;

        // 横方向か縦方向か判定
        if (Mathf.Abs(direction.x) >
            Mathf.Abs(direction.z))
        {
            if (direction.x > 0)
            {
                SetDirection(
                    Direction.Right
                );
            }
            else
            {
                SetDirection(
                    Direction.Left
                );
            }
        }
        else
        {
            if (direction.z > 0)
            {
                SetDirection(
                    Direction.Up
                );
            }
            else
            {
                SetDirection(
                    Direction.Down
                );
            }
        }
    }

    // ========================================
    // 向きを変更
    // ========================================
    void SetDirection(Direction direction)
    {
        CurrentDirection = direction;

        switch (direction)
        {
            case Direction.Up:
                if (upSprite != null)
                    spriteRenderer.sprite = upSprite;
                break;

            case Direction.Down:
                if (downSprite != null)
                    spriteRenderer.sprite = downSprite;
                break;

            case Direction.Left:
                if (leftSprite != null)
                    spriteRenderer.sprite = leftSprite;
                break;

            case Direction.Right:
                if (rightSprite != null)
                    spriteRenderer.sprite = rightSprite;
                break;
        }
    }

    // ========================================
    // 攻撃モード開始
    // ========================================
    public void StartAttackMode()
    {
        attackMode = true;
    }

    // ========================================
    // 攻撃モード終了
    // ========================================
    public void StopAttackMode()
    {
        attackMode = false;
    }
}