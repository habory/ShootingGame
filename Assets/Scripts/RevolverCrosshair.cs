using UnityEngine;

public class RevolverCrosshair : MonoBehaviour {
    [Header("탄수별슬롯오브젝트")]
    public GameObject[] ammoSlots;

    private void OnEnable() {
        if (ammoSlots == null || ammoSlots.Length == 0) return;

        if (ammoSlots.Length > 0 && ammoSlots[0] != null) ammoSlots[0].SetActive(true);
        if (ammoSlots.Length > 1 && ammoSlots[1] != null) ammoSlots[1].SetActive(false);
        if (ammoSlots.Length > 2 && ammoSlots[2] != null) ammoSlots[2].SetActive(false);
    }
    public void UpdateAmmoVisual(int currentAmmo) {
        if (ammoSlots == null || ammoSlots.Length == 0) return;

        foreach (GameObject slot in ammoSlots) {
            if (slot != null) slot.SetActive(false);
        }

        if (currentAmmo >= 3) {
            if (ammoSlots.Length > 0 && ammoSlots[0] != null) ammoSlots[0].SetActive(true);
        }
        else if (currentAmmo == 2) {
            if (ammoSlots.Length > 1 && ammoSlots[1] != null) ammoSlots[1].SetActive(true);
        }
        else if (currentAmmo == 1) {
            if (ammoSlots.Length > 2 && ammoSlots[2] != null) ammoSlots[2].SetActive(true);
        }
    }
}
