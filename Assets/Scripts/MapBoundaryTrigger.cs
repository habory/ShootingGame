using UnityEngine;

public class MapBoundaryTrigger : MonoBehaviour {
    [Header("¼³Á¤")]
    public bool isLeftBoundary;

    private bool isProcessing = false;

    private void OnTriggerEnter2D(Collider2D other) {
        if (isProcessing) return;

        Trash hittingTrash = other.GetComponent<Trash>();
        if (hittingTrash == null) return;
        if (hittingTrash.state != TrashState.Flying) return;

        isProcessing = true;

        if (MapManager.Instance != null) {
            MapManager.Instance.TransitionTrash(this, hittingTrash);
        }

        Invoke(nameof(ResetTrigger), 0.3f);
    }

    private void ResetTrigger() {
        isProcessing = false;
    }

    public void ToggleDirection() {
        isLeftBoundary = !isLeftBoundary;
    }
}