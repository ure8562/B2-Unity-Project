using UnityEngine;

public abstract class BulletBase : MonoBehaviour
{
    [Header("Base Bullet Settings")]
    public float speed = 10f;
    public float lifeTime = 2f;
    public float damage = 10f;

    public UnitBase owner; // 🔹 탄환의 소유자 (Player or Enemy)

    protected virtual void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    protected virtual void Update()
    {
        Move();
    }

    protected abstract void Move(); // 이동 방식은 하위 클래스에서 정의

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        // 기본 충돌 처리: UnitBase 데미지 전달
        UnitBase target = collision.GetComponent<UnitBase>();

        // 🔹 본인(owner)은 피격 대상에서 제외
        if (target == null || target == owner)
            return;

        if (target != null)
        {
            target.TakeDamage(damage);
            OnHitTarget(target);
        }

        Destroy(gameObject);
    }

    protected virtual void OnHitTarget(UnitBase target)
    {
        // 하위 클래스에서 특수 효과(폭발, 관통 등) 구현 가능
    }
}
