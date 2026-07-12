using UnityEngine;

// 1. 전역 무기 타입 정의 (누락되었던 핵심 열거형)
public enum WeaponType { Sniper, Revolver, MachineGun }

// 2. 무기 데이터 구조체 선언 (이 클래스가 유실되어 전역 에러가 났던 것입니다)
[System.Serializable]
public class WeaponData {
    public WeaponType weaponType;
    public string weaponName;
    public int maxAmmo;
    public float fireRate;

    [Header("머신건 전용 세팅")]
    public float rotationSpeed = 360f;
    public float recoilForce = 3f;
}

// 3. 메인 컴포넌트 클래스
public class WeaponFireSystem : MonoBehaviour {
    public static void ExecuteFire(PlayerController player, WeaponData weapon) {
        if (weapon == null) return;

        // 팩토리 패턴을 통해 현재 무기 타입에 맞는 로직을 가져옵니다.
        IWeapon currentWeaponLogic = WeaponFactory.GetWeaponLogic(weapon.weaponType);

        if (currentWeaponLogic != null) {
            currentWeaponLogic.Execute(player, weapon);
        }
    }
}

// 4. 무기 객체 생성 공장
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