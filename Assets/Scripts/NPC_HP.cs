using UnityEngine;

public class NPC_HP : MonoBehaviour
{
    public int maxHP = 50;

    public int currentHP;

    void Start()
    {
        currentHP = maxHP;
    }

    // ダメージを受ける
    public void TakeDamage(int damage)
    {
        currentHP -= damage;

        if (currentHP < 0)
        {
            currentHP = 0;
        }

        Debug.Log("敵HP：" + currentHP);

        // HPが0になったら消す
        if (currentHP <= 0)
        {
            Destroy(gameObject);
        }
    }
}