using UnityEngine;

public class enemy : MonoBehaviour
{
    [Header("基础属性")]
    [SerializeField] private int maxHealth = 200;
    [SerializeField] private int normalAttack = 10;

    [Header("行动值")]
    [SerializeField] private int maxActionValue = 1;

    [Header("当前属性")]
    [SerializeField] private int currentHealth;
    [SerializeField] private int currentActionValue;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public int NormalAttack => normalAttack;
    public int MaxActionValue => maxActionValue;
    public int CurrentActionValue => currentActionValue;
    public bool IsDead => currentHealth <= 0;

    private void Awake()
    {
        InitializeStats();
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        normalAttack = Mathf.Max(0, normalAttack);
        maxActionValue = Mathf.Max(1, maxActionValue);

        if (!Application.isPlaying)
        {
            currentHealth = Mathf.Clamp(currentHealth <= 0 ? maxHealth : currentHealth, 0, maxHealth);
            currentActionValue = Mathf.Clamp(currentActionValue <= 0 ? maxActionValue : currentActionValue, 0, maxActionValue);
        }
    }

    public void InitializeStats()
    {
        currentHealth = maxHealth;
        currentActionValue = maxActionValue;
    }

    /// <summary>
    /// 受到伤害
    /// </summary>
    /// <param name="damage">伤害值</param>
    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);
        
        // 可选：在这里添加受击特效或声音
        Debug.Log($"敌人受到 {damage} 点伤害，剩余生命值: {currentHealth}");
        
        // 检查是否死亡
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void ResetActionValue()
    {
        currentActionValue = maxActionValue;
    }

    public bool ConsumeAction(int amount)
    {
        if (amount <= 0 || currentActionValue < amount)
        {
            return false;
        }

        currentActionValue -= amount;
        return true;
    }

    /// <summary>
    /// 死亡处理
    /// </summary>
    private void Die()
    {
        Debug.Log("敌人被击败！");
        // 在这里添加死亡效果或移除敌人对象
        // 例如: Destroy(gameObject);
    }
}