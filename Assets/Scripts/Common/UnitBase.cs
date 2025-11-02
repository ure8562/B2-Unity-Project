using UnityEngine;

public abstract class UnitBase : MonoBehaviour
{
    [Header("Stats")]
    public float maxHP = 100f;
    protected float currentHP;
    public float moveSpeed = 2f;
    public float CurrentHP => currentHP;

    protected virtual void Start()
    {
        currentHP = maxHP;
    }

    public virtual void TakeDamage(float damage)
    {
        currentHP -= damage;
        if (currentHP <= 0)
            Die();
    }

    protected abstract void Die(); // 각 유닛이 죽을 때 동작을 다르게 하도록
}
