using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Health health = other.GetComponent<Health>();
            if (health != null)
            {
                health.takeDamage(); // 造成 1 点伤害
            }
            Destroy(gameObject); // 销毁子弹
        }
    }
}