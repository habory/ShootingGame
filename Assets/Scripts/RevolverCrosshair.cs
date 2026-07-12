using UnityEngine;

public class RevolverCrosshair : MonoBehaviour {
    [Header("Åº¼öº° ½½·Ô ¿ÀºêÁ§Æ®")]
    public GameObject[] ammoSlots;


    private void OnEnable() {
        if (ammoSlots == null || ammoSlots.Length == 0) return;

        if (ammoSlots[0] != null) ammoSlots[0].SetActive(true);
        if (ammoSlots[1] != null) ammoSlots[1].SetActive(false);
        if (ammoSlots[2] != null) ammoSlots[2].SetActive(false);
    }
    public void UpdateAmmoVisual(int currentAmmo) {
        if (ammoSlots == null || ammoSlots.Length == 0) return;

        foreach (GameObject slot in ammoSlots) {
            if (slot != null) slot.SetActive(false);
        }

        if (currentAmmo == 3 || currentAmmo > 3) {
            if (ammoSlots[0] != null) ammoSlots[0].SetActive(true);
        }
        else if (currentAmmo == 2) {
            if (ammoSlots[1] != null) ammoSlots[1].SetActive(true);
        }
        else if (currentAmmo == 1) {
            if (ammoSlots[2] != null) ammoSlots[2].SetActive(true);
        }
    }
}
