using UnityEngine;
using System.Collections;

public enum TrashState
{
    Ground,
    Held,
    Flying,
    Exploded
}

public class Trash : MonoBehaviour
{
    public TrashState state = TrashState.Ground;

    [Header("폭발 애니메이션")]
    public Animator trashAnimator;

    [Tooltip("폭발 애니메이션 길이")]
    public float explosionTime = 0.5f;

    private bool hasExploded = false;

    public bool CanExplode
    {
        get
        {
            return !hasExploded;
        }
    }

    private Rigidbody2D trashRb;
    private Collider2D trashCol;

    void Awake()
    {
        if (trashAnimator == null)
        {
            trashAnimator = GetComponent<Animator>();
        }

        trashRb = GetComponent<Rigidbody2D>();
        trashCol = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (state == TrashState.Flying)
        {
            state = TrashState.Ground;
        }
    }

    public void Explode()
    {
        if (hasExploded)
            return;

        hasExploded = true;
        state = TrashState.Exploded;

        if (trashRb != null)
        {
            trashRb.linearVelocity = Vector2.zero;
        }

        if (trashAnimator != null)
        {
            trashAnimator.ResetTrigger("Explode");
            trashAnimator.SetTrigger("Explode");
        }
        else
        {
            Debug.LogError(gameObject.name + "에 Animator가 없습니다.");
        }

        StartCoroutine(ResetExplosion());
    }

    IEnumerator ResetExplosion()
    {
        yield return new WaitForSeconds(explosionTime);

        if (trashRb != null)
        {
            trashRb.simulated = true;
            trashRb.linearVelocity = Vector2.zero;
        }

        if (trashCol != null)
        {
            trashCol.enabled = true;
        }

        state = TrashState.Ground;
        hasExploded = false;
    }
}