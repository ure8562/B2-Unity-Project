using UnityEngine;

public class PlayerBullet : BulletBase
{
    protected override void Move()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }
}
