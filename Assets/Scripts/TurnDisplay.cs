
using UnityEngine;
using UnityEngine.UI;

public class TurnDisplay : MonoBehaviour
{
    [Header("ターン画像")]
    public Sprite playerTurnImage;
    public Sprite enemyTurnImage;
    public Image turnImage;

    [Header("キャラクターアイコン")]
    public Image characterIconImage;

    private TurnManager turnManager;

    void Start()
    {
        turnManager = FindFirstObjectByType<TurnManager>();

        UpdateTurnImage();

        // 最初はアイコンを非表示
        if (characterIconImage != null)
        {
            characterIconImage.enabled = false;
        }
    }

    void Update()
    {
        UpdateTurnImage();
    }

    void UpdateTurnImage()
    {
        if (turnManager == null || turnImage == null)
            return;

        if (turnManager.currentTurn == TurnManager.Turn.Player)
        {
            turnImage.sprite = playerTurnImage;
        }
        else
        {
            turnImage.sprite = enemyTurnImage;
        }
    }

    // キャラクター選択時に呼び出す
    public void ShowCharacter(CharacterPortrait portrait)
    {
        if (portrait == null || characterIconImage == null)
            return;

        characterIconImage.sprite = portrait.characterImage;
        characterIconImage.enabled = true;
    }

    // 選択解除時に呼び出す
    public void HideCharacter()
    {
        if (characterIconImage != null)
        {
            characterIconImage.enabled = false;
        }
    }
}
