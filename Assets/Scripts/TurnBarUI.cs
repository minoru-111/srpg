
using UnityEngine;
using UnityEngine.UI;

public class TurnBarUI : MonoBehaviour
{
    public Image barImage;

    public Sprite playerBar;
    public Sprite enemyBar;

    public void SetPlayerTurn()
    {
        barImage.sprite = playerBar;
    }

    public void SetEnemyTurn()
    {
        barImage.sprite = enemyBar;
    }
}
