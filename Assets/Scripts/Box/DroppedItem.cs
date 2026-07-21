using UnityEngine;

public class DroppedItem : MonoBehaviour {
    public ItemType itemType = ItemType.Bakas;

    [Header("ڽ")]
    public WeaponData weaponConfig;

    private void OnTriggerEnter2D(Collider2D other) {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) return;

        switch (itemType) {
            case ItemType.Bakas:
                player.stamina += player.maxStamina * 0.5f;
                if (player.stamina > player.maxStamina) player.stamina = player.maxStamina;
                break;

            case ItemType.WeaponChange:
                if (weaponConfig != null) {

                    player.EquipNewWeapon(weaponConfig);
                }
                break;
        }
        Destroy(gameObject);
    }
}