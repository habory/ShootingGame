using UnityEngine;

public enum TrashState { Ground, Held, Dark, Flying, Exploded }

public class Trash : MonoBehaviour {
    public TrashState state;
    public Animator trashAnimator;
    public string explodedBoolName = "Exploded";

    [Header("재생성설정")]
    public GameObject trashPrefab;
    public GameObject explosionPrefab;
    private Vector3 initialPosition;

    void Awake() {
        initialPosition = transform.position;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (state == TrashState.Flying) {
            state = TrashState.Ground;
        }
    }

    [Header("폭발쿨다운")]
    public float explosionCooldown = 3.0f;
    private float lastExplodeTime = -999f;
    public bool CanExplode => Time.time >= lastExplodeTime + explosionCooldown;

    public void Explode() {
        if (!CanExplode) return;

        lastExplodeTime = Time.time;

        if (explosionPrefab != null) {
            GameObject expObj = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Explosion exp = expObj.GetComponent<Explosion>();
            if (exp != null) {
                exp.damage = 5;
            }
        }

        // 쓰레기가 사라지지 않고 필드에 그대로 남아있도록 처리
        transform.SetParent(null);
        state = TrashState.Ground;

        Collider2D trashCol = GetComponent<Collider2D>();
        if (trashCol != null) {
            trashCol.enabled = true;
        }

        Rigidbody2D trashRb = GetComponent<Rigidbody2D>();
        if (trashRb != null) {
            trashRb.simulated = true;
        }
    }
}
