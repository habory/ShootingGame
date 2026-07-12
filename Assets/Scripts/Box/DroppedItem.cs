using UnityEngine;

public class DroppedItem : MonoBehaviour {
    public ItemType itemType = ItemType.Bakas;

    [Header("무기박스 설정")]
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
                    // 무기를 장착하면서 해당 무기의 최대 탄약만큼 채워줌
                    player.EquipNewWeapon(weaponConfig);
                }
                break;
        }
        Destroy(gameObject);
    }
}