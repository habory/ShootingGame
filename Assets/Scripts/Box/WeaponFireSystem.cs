using UnityEngine;


public enum WeaponType { Sniper, Revolver, MachineGun }


[System.Serializable]
public class WeaponData {
    public WeaponType weaponType;
    public string weaponName;
    public int maxAmmo;
    public float fireRate;

    [Header("ӽŰ")]
    public float rotationSpeed = 360f;
    public float recoilForce = 3f;
}

// 3.  Ʈ Ŭ
public class WeaponFireSystem : MonoBehaviour {
    public static void ExecuteFire(PlayerController player, WeaponData weapon) {
        if (weapon == null) return;


        IWeapon currentWeaponLogic = WeaponFactory.GetWeaponLogic(weapon.weaponType);

        if (currentWeaponLogic != null) {
            currentWeaponLogic.Execute(player, weapon);
        }
    }
}

// 4.  ü
public static class WeaponFactory {
    public static IWeapon GetWeaponLogic(WeaponType type) {
        return type switch {
            WeaponType.Sniper => new SniperWeapon(),
            WeaponType.Revolver => new RevolverWeapon(),
            WeaponType.MachineGun => new MachineGunWeapon(),
            _ => null
        };
    }
}