using UnityEngine;

// 1.
public class SniperWeapon : IWeapon {
    public void Execute(PlayerController player, WeaponData config) {
        player.Invoke("Fire", 0f);
        player.ExitAim();
    }
}

// 2.
public class RevolverWeapon : IWeapon {
    public void Execute(PlayerController player, WeaponData config) {
        if (player.currentAmmo > 0) {
            player.Invoke("Fire", 0f);
            player.currentAmmo--;
            if (player.currentAmmo <= 0) player.ExitAim();
        }
    }
}

// 3. ӽŰ
public class MachineGunWeapon : IWeapon {
    public void Execute(PlayerController player, WeaponData config) {
        if (player.currentAmmo > 0) {
            player.RotateMachineGunUI(config.rotationSpeed);
            player.FireMachineGunPoints();
            player.ApplyRecoil(config.recoilForce);
            player.currentAmmo--;
        }
    }
}