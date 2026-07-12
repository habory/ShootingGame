using UnityEngine;

public class SpawnManager : MonoBehaviour {
    public static SpawnManager Instance;

    public Transform[] roomSpawnPoints;

    [Header("상자 프리팹")]
    public GameObject itemBoxPrefab;   // 아이템 상자
    public GameObject weaponBoxPrefab; // 무기 상자

    private void Awake() {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public Vector3 GetSpawnPosition(int roomIndex, bool isPlayer2) {
        Vector3 basePos = roomSpawnPoints[roomIndex].position;
        float offset = isPlayer2 ? 2.0f : -2.0f;
        return new Vector3(basePos.x + offset, basePos.y + 1.0f, basePos.z);
    }

    public void SpawnBoxesInRoom(int roomIndex) {
        if (roomSpawnPoints == null || roomIndex < 0 || roomIndex >= roomSpawnPoints.Length) return;
        if (roomSpawnPoints[roomIndex] == null) return;

        CleanUpOldBoxes();

        Vector3 roomBasePos = roomSpawnPoints[roomIndex].position;

        Vector3 itemBoxPos = roomBasePos + new Vector3(Random.Range(-4f, 4f), Random.Range(1f, 3f), 0f);
        Vector3 weaponBoxPos = roomBasePos + new Vector3(Random.Range(-4f, 4f), Random.Range(1f, 3f), 0f);

        int safetyLoop = 0;
        while (Vector2.Distance(itemBoxPos, weaponBoxPos) < 2f && safetyLoop < 100) {
            weaponBoxPos = roomBasePos + new Vector3(Random.Range(-4f, 4f), Random.Range(1f, 3f), 0f);
            safetyLoop++;
        }

        // 4. 프리팹 생성
        if (itemBoxPrefab != null) {
            GameObject itemBox = Instantiate(itemBoxPrefab, itemBoxPos, Quaternion.identity);
            itemBox.name = "Spawned_ItemBox";
        }
        if (weaponBoxPrefab != null) {
            GameObject weaponBox = Instantiate(weaponBoxPrefab, weaponBoxPos, Quaternion.identity);
            weaponBox.name = "Spawned_WeaponBox";
        }
    }

    private void CleanUpOldBoxes() {
        GameObject[] oldBoxes = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach (GameObject box in oldBoxes) {
            if (box.name == "Spawned_ItemBox" || box.name == "Spawned_WeaponBox") {
                Destroy(box);
            }
        }
    }
}

