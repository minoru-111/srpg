
using UnityEngine;
using UnityEngine.UI;

public class TurnPanelUI : MonoBehaviour
{
    public Image panelImage;

    public Sprite playerPanel;
    public Sprite enemyPanel;

    public void SetPlayerTurn()
    {
        panelImage.sprite = playerPanel;
    }

    public void SetEnemyTurn()
    {
        panelImage.sprite = enemyPanel;
    }
}
