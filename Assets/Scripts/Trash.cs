using UnityEngine;

public enum TrashState { Ground, Held, Dark, Flying, Exploded }

public class Trash : MonoBehaviour {
    public TrashState state;
    public Animator trashAnimator;
    public string explodedBoolName = "Exploded";

    [Header("리스폰 원본 프리팹")]
    public GameObject trashPrefab;
    private Vector3 initialPosition;

    void Awake() {
        initialPosition = transform.position;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (state == TrashState.Flying) {
            state = TrashState.Ground;
        }
    }

    public void Explode() {
        if (trashPrefab != null) {
            GameObject helperObj = new GameObject("TrashRespawnHelper");
            TrashRespawnHelper helper = helperObj.AddComponent<TrashRespawnHelper>();
            helper.Setup(trashPrefab, initialPosition, 3.0f);
        }

        Destroy(gameObject);
    }
}