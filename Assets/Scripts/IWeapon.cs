using UnityEngine;

public interface IWeapon {
    void Execute(PlayerController player, WeaponData config);
}
