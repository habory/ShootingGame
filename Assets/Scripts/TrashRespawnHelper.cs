using UnityEngine;
using System.Collections;

public class TrashRespawnHelper : MonoBehaviour {
    private GameObject prefabToSpawn;
    private Vector3 spawnPosition;
    private float delay;

    public void Setup(GameObject prefab, Vector3 position, float respawnDelay) {
        prefabToSpawn = prefab;
        spawnPosition = position;
        delay = respawnDelay;
        StartCoroutine(WaitAndSpawn());
    }

    private IEnumerator WaitAndSpawn() {
        yield return new WaitForSeconds(delay);

        if (prefabToSpawn != null) {
            GameObject newTrash = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);

            Trash trashComponent = newTrash.GetComponent<Trash>();
            if (trashComponent != null) {
                trashComponent.trashPrefab = prefabToSpawn;
            }
        }

        Destroy(gameObject);
    }
}