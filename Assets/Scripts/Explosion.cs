using UnityEngine;

public class Explosion : MonoBehaviour
{
    public int damage = 1;
    public float lifeTime = 0.3f;

    public float knockbackForce = 10f;
    public float stunTime = 0.4f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth health = other.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(damage);
        }

        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.ApplyExplosionHit(
                transform.position,
                knockbackForce,
                stunTime
            );
        }
    }
}
