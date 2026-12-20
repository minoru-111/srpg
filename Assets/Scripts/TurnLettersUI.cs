
using UnityEngine;
using UnityEngine.UI;

public class TurnLettersUI : MonoBehaviour
{
    public Image[] letterImages = new Image[8];

    public Sprite[] playerLetters = new Sprite[8];
    public Sprite[] enemyLetters = new Sprite[8];

    public void SetPlayerTurn()
    {
        SetLetters(playerLetters);
    }

    public void SetEnemyTurn()
    {
        SetLetters(enemyLetters);
    }

    void SetLetters(Sprite[] letters)
    {
        for (int i = 0; i < letterImages.Length; i++)
        {
            if (letterImages[i] == null) continue;

            if (i < letters.Length && letters[i] != null)
            {
                letterImages[i].sprite = letters[i];
                letterImages[i].gameObject.SetActive(true);
            }
            else
            {
                letterImages[i].gameObject.SetActive(false);
            }
        }
    }
}
