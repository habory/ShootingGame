using UnityEngine;

public class LootBox : MonoBehaviour {
    public BoxType boxType = BoxType.ItemBox;
    public GameObject[] dropPrefabs;
    public GameObject breakEffect;

    public void BreakBox() {
        if (breakEffect != null) Instantiate(breakEffect, transform.position, Quaternion.identity);

        if (dropPrefabs != null && dropPrefabs.Length > 0) {
            int rand = Random.Range(0, dropPrefabs.Length);

            if (dropPrefabs[rand] != null) {
                GameObject dropped = Instantiate(dropPrefabs[rand], transform.position, Quaternion.identity);
                if (boxType == BoxType.WeaponBox) Destroy(dropped, 10f);
            }
            else {
                Debug.LogWarning($"{gameObject.name}:  迭  ´");
            }
        }
        else {
            Debug.LogWarning($"{gameObject.name}: Drop Prefabs ĭ ");
        }

        Destroy(gameObject);
    }
}