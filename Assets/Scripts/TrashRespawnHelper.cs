using UnityEngine;
using System.Collections;

public class TrashRespawnHelper : MonoBehaviour {
    private GameObject prefabToSpawn;
    private Vector3 spawnPosition;
    private float delay;
    private bool isTempClone;

    public void Setup(GameObject prefab, Vector3 position, float respawnDelay, bool isTemporary) {
        prefabToSpawn = prefab;
        spawnPosition = position;
        delay = respawnDelay;
        isTempClone = isTemporary;
        StartCoroutine(WaitAndSpawn());
    }

    private IEnumerator WaitAndSpawn() {
        yield return new WaitForSeconds(delay);

        if (prefabToSpawn != null) {
            GameObject newTrash = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
            newTrash.SetActive(true);

            Trash trashComponent = newTrash.GetComponent<Trash>();
            if (trashComponent != null) {
                trashComponent.trashPrefab = isTempClone ? null : prefabToSpawn;
            }

            if (isTempClone) {
                Destroy(prefabToSpawn);
            }
        }

        Destroy(gameObject);
    }
}