using UnityEngine;

public class Player : UnitBase
{
    public new float CurrentHP => currentHP;

    protected override void Start()
    {
        base.Start();
        // 플레이어 초기화용 코드 여기에 추가 가능
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        Debug.Log($"Player hit! Current HP: {currentHP}");
    }

    protected override void Die()
    {
        Debug.Log("Player Dead!");
        // 나중에: 게임 오버 UI 호출
        Destroy(gameObject);
    }
}
