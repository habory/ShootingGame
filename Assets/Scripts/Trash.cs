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

    public void Explode() {
        if (explosionPrefab != null) {
            GameObject expObj = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Explosion exp = expObj.GetComponent<Explosion>();
            if (exp != null) {
                exp.damage = 5;
            }
        }

        GameObject spawnTarget = trashPrefab;

        if (spawnTarget == null) {
            GameObject shadowClone = Instantiate(gameObject);
            shadowClone.SetActive(false);
            Trash cloneComponent = shadowClone.GetComponent<Trash>();
            if (cloneComponent != null) {
                cloneComponent.state = TrashState.Ground;
            }
            spawnTarget = shadowClone;
        }

        Vector3 spawnPos = initialPosition;
        if (MapManager.Instance != null) {
            float centralX = MapManager.Instance.GetCurrentMapCentralX();
            spawnPos = new Vector3(centralX, initialPosition.y, initialPosition.z);
        }

        GameObject helperObj = new GameObject("TrashRespawnHelper");
        TrashRespawnHelper helper = helperObj.AddComponent<TrashRespawnHelper>();
        helper.Setup(spawnTarget, spawnPos, 3.0f, trashPrefab == null);

        Destroy(gameObject);
    }
}
