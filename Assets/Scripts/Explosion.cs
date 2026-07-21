using UnityEngine;
using System.Collections.Generic;

public class Explosion : MonoBehaviour
{
    public int damage = 5;
    public float lifeTime = 0.3f;

    public float knockbackForce = 12f;
    public float stunTime = 0.4f;
    public float explosionRadius = 2.5f;

    private HashSet<PlayerController> hitPlayers = new HashSet<PlayerController>();

    void Start()
    {
        damage = 5;
        ApplyExplosionToPoint();
        Destroy(gameObject, lifeTime);
    }

    private void ApplyToPlayer(PlayerController player)
    {
        if (player == null || hitPlayers.Contains(player)) return;

        hitPlayers.Add(player);

        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(damage);
        }

        player.ApplyExplosionHit(
            transform.position,
            knockbackForce,
            stunTime
        );
    }

    void ApplyExplosionToPoint()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit != null)
            {
                PlayerController player = hit.GetComponentInParent<PlayerController>();
                if (player == null) player = hit.GetComponent<PlayerController>();
                ApplyToPlayer(player);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) player = other.GetComponent<PlayerController>();
        ApplyToPlayer(player);
    }
}
