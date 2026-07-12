using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapManager : MonoBehaviour {
    public static MapManager Instance;

    [Header("플레이어 연결")]
    public PlayerController player1;
    public PlayerController player2;

    [Header("카메라 연결")]
    public Transform mainCamera;

    [Header("자동정렬 설정")]
    public Transform mapContainer;
    public List<float> cameraXPositions = new List<float>();

    [Header("설정")]
    public float screenEntryOffset = 12f;
    private int currentMapIndex = 4;

    [ContextMenu("자동 좌표계산")]
    public void GeneratePositions() {
        if (mapContainer == null) return;

        cameraXPositions.Clear();
        List<Transform> children = new List<Transform>();

        for (int i = 0; i < mapContainer.childCount; i++) {
            children.Add(mapContainer.GetChild(i));
        }

        children.Sort((a, b) => a.position.x.CompareTo(b.position.x));

        foreach (Transform child in children) {
            cameraXPositions.Add(child.position.x);
        }
        Debug.Log($"맵좌표 자동생성 완료 (총 {cameraXPositions.Count}개)");
    }

    void Awake() {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void TransitionMap(bool toLeft) {
        if (toLeft && currentMapIndex > 0) currentMapIndex--;
        else if (!toLeft && currentMapIndex < cameraXPositions.Count - 1) currentMapIndex++;
        else return;

        float targetX = cameraXPositions[currentMapIndex];

        if (mainCamera != null) {
            mainCamera.position = new Vector3(targetX, mainCamera.position.y, mainCamera.position.z);
        }
    }

    public void TransitionTrash(MapBoundaryTrigger triggeredWall, Trash trash) {
        if (triggeredWall == null) return;

        bool isLeftWall = triggeredWall.isLeftBoundary;
        int oldIndex = currentMapIndex;

        // 왼쪽 벽)에 부딪혔으면 왼쪽 방으로(--), 오른쪽 벽에 부딪혔으면 오른쪽 방으로(++)
        if (isLeftWall && currentMapIndex > 0) {
            currentMapIndex--;
        }
        else if (!isLeftWall && currentMapIndex < cameraXPositions.Count - 1) {
            currentMapIndex++;
        }
        else {
            return;
        }

        triggeredWall.ToggleDirection();

        float targetX = cameraXPositions[currentMapIndex];
        float deltaX = targetX - cameraXPositions[oldIndex];

        // 카메라 이동
        if (mainCamera != null) mainCamera.position = new Vector3(targetX, mainCamera.position.y, mainCamera.position.z);

        // 쓰레기 강제 중앙 이동
        if (trash != null) {
            trash.transform.SetParent(null);
            trash.transform.position = new Vector3(targetX, trash.transform.position.y, trash.transform.position.z);

            Rigidbody2D trashRb = trash.GetComponent<Rigidbody2D>();
            if (trashRb != null) {
                trashRb.simulated = true;
                trashRb.linearVelocity = Vector2.zero;
                trashRb.angularVelocity = 0;
            }
            trash.state = TrashState.Ground;
        }

        StartCoroutine(ExecutePlayerTeleport(deltaX, targetX, isLeftWall));
    }

    private IEnumerator ExecutePlayerTeleport(float deltaX, float targetX, bool isLeftWall) {
        player1.enabled = false; player2.enabled = false;
        Rigidbody2D rb1 = player1.GetComponent<Rigidbody2D>();
        Rigidbody2D rb2 = player2.GetComponent<Rigidbody2D>();
        Collider2D col1 = player1.GetComponent<Collider2D>();
        Collider2D col2 = player2.GetComponent<Collider2D>();

        if (rb1 != null) { rb1.simulated = false; rb1.linearVelocity = Vector2.zero; }
        if (rb2 != null) { rb2.simulated = false; rb2.linearVelocity = Vector2.zero; }
        if (col1 != null) col1.enabled = false;
        if (col2 != null) col2.enabled = false;

        yield return new WaitForEndOfFrame();

        Vector3 p1NextPos = player1.gameObject.transform.position + new Vector3(deltaX, 0, 0);
        Vector3 p2NextPos = player2.gameObject.transform.position + new Vector3(deltaX, 0, 0);

        if (isLeftWall) {
            float entryX = targetX + screenEntryOffset;
            p2NextPos = new Vector3(entryX, player2.gameObject.transform.position.y, player2.gameObject.transform.position.z);
        }
        else {
            float entryX = targetX - screenEntryOffset;
            p1NextPos = new Vector3(entryX, player1.gameObject.transform.position.y, player1.gameObject.transform.position.z);
        }
        player1.gameObject.transform.position = p1NextPos;
        player2.gameObject.transform.position = p2NextPos;

        if (rb1 != null) rb1.position = p1NextPos;
        if (rb2 != null) rb2.position = p2NextPos;

        Physics2D.SyncTransforms();
        yield return new WaitForFixedUpdate();

        if (col1 != null) col1.enabled = true;
        if (col2 != null) col2.enabled = true;
        if (rb1 != null) rb1.simulated = true;
        if (rb2 != null) rb2.simulated = true;

        yield return new WaitForSeconds(0.05f);

        player1.enabled = true; player2.enabled = true;
        player1.isTeleporting = false; player2.isTeleporting = false;
    }
}