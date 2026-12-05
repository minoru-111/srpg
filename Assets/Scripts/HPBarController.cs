using UnityEngine;
using UnityEngine.UI;

public class HPBarController : MonoBehaviour
{
    public PlayerHP playerHP;
    public Slider hpSlider;

    // HPゲージの色
    public Image fillImage;

    void Start()
    {
        hpSlider.maxValue = playerHP.maxHP;
        hpSlider.value = playerHP.currentHP;

        UpdateHPColor();
    }

    void Update()
    {
        hpSlider.value = playerHP.currentHP;

        UpdateHPColor();
    }

    void UpdateHPColor()
    {
        float hpPercent =
            (float)playerHP.currentHP /
            playerHP.maxHP;

        if (hpPercent > 0.7f)
        {
            // HPが多い
            fillImage.color = Color.green;
        }
        else if (hpPercent > 0.3f)
        {
            // HPが半分くらい
            fillImage.color = Color.yellow;
        }
        else
        {
            // HPが少ない
            fillImage.color = Color.red;
        }
    }
}