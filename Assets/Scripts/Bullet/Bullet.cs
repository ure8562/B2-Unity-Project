using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 2f;
    public float damage = 10f;

    void Start()
    {
        Destroy(gameObject, lifeTime); // ÀÚµ¿ ¼Ò¸ê
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        UnitBase unit = collision.GetComponent<UnitBase>();
        if (unit != null)
        {
            unit.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
