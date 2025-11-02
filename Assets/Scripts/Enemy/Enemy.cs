using UnityEngine;

//public class Enemy : MonoBehaviour
public class Enemy : UnitBase
{
    private Transform player;

    protected override void Start()
    {
        base.Start();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        Vector2 dir = (player.position - transform.position).normalized;
        transform.position += (Vector3)dir * moveSpeed * Time.deltaTime;
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        // ³ªÁß¿¡: ÇÇ°Ý ÀÌÆåÆ®, »ö»ó ±ôºýÀÓ µî
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.TakeDamage(20f); // ¿¹½Ã: ´êÀ¸¸é 20 µ¥¹ÌÁö
            return;
        }

        if (other.CompareTag("Bullet"))
        {
            Destroy(other.gameObject);
            TakeDamage(10f);
        }
    }

    protected override void Die()
    {
        PlayerExp.Instance?.GainExp(10); // °æÇèÄ¡ 10 È¹µæ
        Destroy(gameObject);
    }
}
