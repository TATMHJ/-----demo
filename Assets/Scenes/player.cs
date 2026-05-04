using UnityEngine;

public class player : MonoBehaviour
{
    [Header("基础属性")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int maxMana = 100;
    [SerializeField] private int normalAttack = 20;

    [SerializeField] private int skill1Attack = 40;

    [Header("行动值")]
    [SerializeField] private int maxActionValue = 1;

    [Header("当前属性")]
    [SerializeField] private int currentHealth;
    [SerializeField] private int currentMana;
    [SerializeField] private int currentActionValue;

    public int MaxHealth => maxHealth;
    public int MaxMana => maxMana;
    public int NormalAttack => normalAttack;
    public int CurrentHealth => currentHealth;
    public int CurrentMana => currentMana;
    public int MaxActionValue => maxActionValue;
    public int CurrentActionValue => currentActionValue;
    public bool IsDead => currentHealth <= 0;

    public int Skill1Attack => skill1Attack;

    private void Awake()
    {
        InitializeStats();
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        maxMana = Mathf.Max(0, maxMana);
        normalAttack = Mathf.Max(0, normalAttack);
        maxActionValue = Mathf.Max(1, maxActionValue);

        if (!Application.isPlaying)
        {
            currentHealth = Mathf.Clamp(currentHealth <= 0 ? maxHealth : currentHealth, 0, maxHealth);
            currentMana = Mathf.Clamp(currentMana <= 0 ? maxMana : currentMana, 0, maxMana);
            currentActionValue = Mathf.Clamp(currentActionValue <= 0 ? maxActionValue : currentActionValue, 0, maxActionValue);
        }
    }

    public void InitializeStats()
    {
        currentHealth = maxHealth;
        currentMana = maxMana;
        currentActionValue = maxActionValue;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);
    }

    public void Heal(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    public bool ConsumeMana(int amount)
    {
        if (amount <= 0 || currentMana < amount)
        {
            return false;
        }

        currentMana -= amount;
        return true;
    }

    public void RestoreMana(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        currentMana = Mathf.Min(maxMana, currentMana + amount);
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

    public void SetMaxHealth(int value, bool refill = true)
    {
        maxHealth = Mathf.Max(1, value);
        currentHealth = refill ? maxHealth : Mathf.Min(currentHealth, maxHealth);
    }

    public void SetMaxMana(int value, bool refill = true)
    {
        maxMana = Mathf.Max(0, value);
        currentMana = refill ? maxMana : Mathf.Min(currentMana, maxMana);
    }

    public void SetNormalAttack(int value)
    {
        normalAttack = Mathf.Max(0, value);
    }
}
