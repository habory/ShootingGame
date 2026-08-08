using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour {
    [Header("조작키")]
    public KeyCode leftKey = KeyCode.A;
    public KeyCode rightKey = KeyCode.D;
    public KeyCode jumpKey = KeyCode.W;
    public KeyCode downKey = KeyCode.S;

    [Header("조준키")]
    public KeyCode aimKey = KeyCode.Space;

    [Header("이동")]
    public float moveSpeed = 6f;
    public float jumpForce = 24f;
    public float runSpeed = 10f;
    public bool isTeleporting = false;

    [Header("방향")]
    public SpriteRenderer visualRenderer;
    public bool spriteFacesRight = true;

    [Header("스태미나")]
    public float maxStamina = 100f;
    public float stamina = 100f;
    public float staminaDrain = 25f;
    public float staminaRecover = 20f;

    [Header("UI")]
    public GameObject deathImageObject;
    public GameObject respawnArrowObject;
    public GameObject statMenuUIObject;
    public UnityEngine.UI.Image reloadGaugeImage;
    public Transform weaponTransform;
    public ParticleSystem shootParticle;
    public GameObject visualRoot;

    private bool isRespawning = false;
    private Collider2D playerCollider;

    [Header("스태미나UI")]
    public Image[] staminaFill = new Image[3];
    public Transform staminaUIRoot;

    [Header("구르기")]
    public float rollSpeed = 16f;
    public float rollTime = 0.25f;
    public float rollChainTime = 0.5f;
    public float rollStaminaCost = 20f;

    private bool isRolling = false;
    private float rollTimer = 0f;
    private float lastRollEndTime = -10f;
    private KeyCode lastRollKey;
    private Vector2 rollDirection = Vector2.right;

    [Header("점프애니")]
    public string jumpBoolName = "Jump";

    [Header("대시")]
    public float doubleTapTime = 0.3f;

    private float lastLeftTapTime = -10f;
    private float lastRightTapTime = -10f;
    private bool isRunning = false;

    // 어떤 방향키로 달리고 있는지 기억
    private KeyCode runningKey = KeyCode.None;

    // 달리던 키를 뗀 뒤 구르기 입력을 기다리는 상태
    private bool waitingForRollInput = false;

    // 구르기 입력 가능 마지막 시간
    private float rollInputDeadline = -1f;

    [Header("지면감지")]
    public Transform groundCheckPoint;
    public float groundCheckRadius = 0.15f;
    public LayerMask platformLayer;

    [Header("사망애니")]
    public string deathTriggerName = "Death";
    public string idleStateName = "idle";

    [Header("넉백애니")]
    public string knockRecoverTriggerName = "KnockRecover";
    public float knockRecoverLockTime = 0.15f;

    private bool isKnockRecovering = false;

    [Header("낙하충격")]
    public float mediumFallHeight = 4f;
    public float highFallHeight = 8f;
    public float mediumLandStunTime = 0.3f;
    public float highLandStunTime = 1f;
    public float mediumLandKnockback = 2f;
    public float highLandKnockback = 5f;

    private bool wasGroundedLastFrame = false;
    private float fallStartY;
    private bool isFalling = false;
    private bool isStunned = false;
    private float stunTimer = 0f;

    [Header("낙하애니")]
    public Animator playerAnimator;
    public string fallStateParamName = "Fallstate";
    public float lowLandMinHeight = 0.5f;
    public string landTriggerName = "Land";

    [Header("달리기애니")]
    public string runBoolName = "Run";

    [Header("구르기애니")]
    public string rollBoolName = "Roll";

    [Header("투척애니")]
    public string shortThrowTriggerName = "ShortThrow";
    public string longThrowTriggerName = "LongThrow";

    [Range(0f, 1f)]
    public float throwSplitChargeRatio = 0.55f;

    [Header("조준사격")]
    public GameObject crosshairPrefab;
    public PlayerHealth targetHealth;
    public float hitRadius = 0.08f;

    [Header("스나이퍼애니")]
    public string sniperAimBoolName = "SniperAim";

    [Header("조준경조각")]
    public GameObject[] crosshairPieces;

    [Header("조준경프리팹")]
    [SerializeField] public GameObject sniperCrosshairPrefab;
    [SerializeField] public GameObject revolverCrosshairPrefab;
    [SerializeField] public GameObject machineGunCrosshairPrefab;

    [Header("조준관성")]
    public float crosshairMaxSpeed = 12f;
    public float crosshairAcceleration = 40f;
    public float crosshairDeceleration = 25f;
    private Vector2 crosshairVelocity = Vector2.zero;
    private bool isMachineGunReadyToFire = false;
    private Vector2 recoilOffset = Vector2.zero;

    [Header("반동설정")]
    public float recoilReturnSpeed = 15f;
    public float maxRecoilOffset = 3.5f;

    [Header("근접가속")]
    public float proximityThreshold = 4f;
    public float maxSpeedMultiplier = 1.6f;

    [Header("플랫폼이동")]
    public float coyoteTime = 0.15f;
    private float coyoteTimeCounter;
    public float jumpBufferTime = 0.15f;
    private float jumpBufferCounter;

    [Header("중력설정")]
    [Tooltip("낙하배수")]
    public float fallMultiplier = 3.5f;
    [Tooltip("저점프배수")]
    public float lowJumpMultiplier = 3f;

    private bool isHoldingJump = false;

    [Header("쓰레기키")]
    public KeyCode throwKey = KeyCode.Space;

    [Header("투척설정")]
    public float minThrowForce = 8f;
    public float maxThrowForce = 18f;
    public float maxChargeTime = 1.2f;
    public float shortThrowReleaseDelay = 0.12f;
    public float throwForce = 12f;
    public float throwUpForce = 4f;

    private bool isChargingThrow = false;
    private float throwChargeTimer = 0f;
    private Vector2 lastMoveDirection = Vector2.right;

    [Header("쓰레기줍기")]
    public Transform holdPoint;
    public float pickupRange = 1.2f;
    public LayerMask trashLayer;

    private Trash holdingTrash;

    [Header("단방향플랫폼")]
    public float dropThroughTime = 0.25f;
    public string playerLayerName = "Player";
    public string oneWayPlatformLayerName = "OneWayPlatform";

    private bool isDroppingThrough = false;
    private int playerLayerIndex;
    private int oneWayPlatformLayerIndex;

    private Rigidbody2D rb;
    private bool isAlive = true;
    private bool isAiming = false;
    private GameObject crosshairObj;

    private PlayerHealth playerHealth;
    public bool IsGrounded { get; private set; }
    public Collider2D StandingPlatform { get; private set; }

    private Vector3 respawnPosition;

    [Header("무기시스템")]
    public WeaponData activeWeapon;
    public int currentAmmo;

    [Header("머신건설정")]
    public Transform machineGunUiGroup;
    public Transform[] machineGunHitPoints;
    private float nextFireTime = 0f;

    [Header("장전설정")]
    public float crosshairReturnSpeed = 4f;
    public float reloadDuration = 1.5f;
    private bool isReloading = false;

    public void EquipNewWeapon(WeaponData newWeapon) {
        activeWeapon = newWeapon;
        if (crosshairObj != null) Destroy(crosshairObj);

        if (newWeapon.weaponType == WeaponType.Sniper) {
            crosshairPrefab = sniperCrosshairPrefab;
            currentAmmo = newWeapon.maxAmmo;
        } else if (newWeapon.weaponType == WeaponType.Revolver) {
            crosshairPrefab = revolverCrosshairPrefab;
            currentAmmo = newWeapon.maxAmmo;
        } else if (newWeapon.weaponType == WeaponType.MachineGun) {
            crosshairPrefab = machineGunCrosshairPrefab;
            currentAmmo = newWeapon.maxAmmo;
        }

        if (crosshairPrefab != null) {
            crosshairObj = Instantiate(crosshairPrefab);
            crosshairObj.SetActive(false);
        }
    }

    public Vector2 GetCrosshairPosition() => crosshairObj != null ? (Vector2)crosshairObj.transform.position : (Vector2)transform.position;

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
        respawnPosition = transform.position;
        playerCollider = GetComponent<Collider2D>();
        playerHealth = GetComponent<PlayerHealth>();
        if (playerAnimator == null) playerAnimator = GetComponent<Animator>();
        playerLayerIndex = LayerMask.NameToLayer(playerLayerName);
        oneWayPlatformLayerIndex = LayerMask.NameToLayer(oneWayPlatformLayerName);
    }

    void Start() {
        WeaponData defaultSniper = new WeaponData();
        defaultSniper.weaponType = WeaponType.Sniper;
        defaultSniper.weaponName = "기본 스나이퍼";
        defaultSniper.fireRate = 0.5f;
        defaultSniper.maxAmmo = 6;
        EquipNewWeapon(defaultSniper);
        SetDeathUI(false, false);

        if (reloadGaugeImage != null) {
            reloadGaugeImage.gameObject.SetActive(false);
            Transform parent = reloadGaugeImage.transform.parent;
            if (parent != null && parent.GetComponent<Canvas>() == null) {
                parent.gameObject.SetActive(false);
            }
        }
    }

    public void AddMoveSpeed(float amount) { moveSpeed += amount; }
    public void AddJumpForce(float amount) { jumpForce += amount; }

    void Update() {
        if (isTeleporting) {
            if (rb != null) rb.linearVelocity = Vector2.zero;
            return;
        }
        if (!isAlive) return;

        if (!isAiming && crosshairObj != null) {
            crosshairObj.transform.position = Vector3.Lerp(
                crosshairObj.transform.position, transform.position,
                crosshairReturnSpeed * Time.deltaTime);
        }

        if (isAiming && crosshairObj != null && weaponTransform != null) {
            Vector3 dir = crosshairObj.transform.position - weaponTransform.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            weaponTransform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        UpdateGroundCheck();
        HandleLandingStun();
        HandleJumpAnimation();
        HandleFallAnimation();
        HandleTimers();

        if (Input.GetKeyUp(jumpKey))
            isHoldingJump = false;

        if (isStunned) {
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0f) {
                isStunned = false;
                isKnockRecovering = false;
                if (playerAnimator != null && isAlive) playerAnimator.Play(idleStateName, 0, 0f);
            }
            UpdateStaminaBar();
            return;
        }

        HandleTrashPickup();

        if (isRolling) {
            SetRunAnimation(false);
            HandleRoll();
            UpdateStaminaBar();
            return;
        }

        if (isAiming) { SetRunAnimation(false); HandleAimMode(); }
        else HandleMoveMode();

        ApplySnappyGravity();
        UpdateStaminaBar();
    }

    IEnumerator DropThroughPlatform() {
        isDroppingThrough = true;
        Collider2D playerCollider = GetComponent<Collider2D>();
        Collider2D platform = StandingPlatform;
        Physics2D.IgnoreCollision(playerCollider, platform, true);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, -5f);
        yield return new WaitForSeconds(dropThroughTime);
        if (platform != null) Physics2D.IgnoreCollision(playerCollider, platform, false);
        isDroppingThrough = false;
    }

    void UpdateFacingDirection(float dir) {
        if (visualRenderer == null) return;
        if (dir > 0f) visualRenderer.flipX = !spriteFacesRight;
        else if (dir < 0f) visualRenderer.flipX = spriteFacesRight;
    }

    public void ApplyExplosionHit(Vector2 explosionPosition, float knockbackForce, float stunTime) {
        if (!isAlive) return;
        ExitAim();
        if (isRolling)
        {
            IgnoreTrashCollision(false);
        }
        isRolling = false; isRunning = false; isChargingThrow = false;
        if (playerAnimator != null) {
            playerAnimator.SetBool(runBoolName, false);
            playerAnimator.SetBool(rollBoolName, false);
            playerAnimator.SetBool(jumpBoolName, false);
            playerAnimator.ResetTrigger(landTriggerName);
            playerAnimator.ResetTrigger(shortThrowTriggerName);
            playerAnimator.ResetTrigger(longThrowTriggerName);
        }
        isStunned = true; isKnockRecovering = true;
        stunTimer = Mathf.Max(stunTime, knockRecoverLockTime);
        PlayKnockRecoverAnimation();
        if (playerAnimator != null) playerAnimator.Play(knockRecoverTriggerName, 0, 0f);

        Vector2 knockbackDir = ((Vector2)transform.position - explosionPosition);
        float distance = knockbackDir.magnitude;
        knockbackDir = distance < 0.1f ? new Vector2(Random.Range(-1f, 1f), 1f).normalized : knockbackDir.normalized;
        float factor = Mathf.Clamp(1f - (distance / 4f), 0.6f, 1f);
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(knockbackDir * knockbackForce * factor * 0.8f, ForceMode2D.Impulse);
    }

    void UpdateStaminaBar() {
        if (staminaFill == null || staminaFill.Length < 3) return;
        float oneBar = maxStamina / 3f;
        for (int i = 0; i < 3; i++) {
            if (staminaFill[i] == null) continue;
            staminaFill[i].fillAmount = Mathf.Clamp(stamina - (oneBar * i), 0f, oneBar) / oneBar;
        }
        if (staminaUIRoot != null) staminaUIRoot.gameObject.SetActive(true);
    }

    void HandleTimers() {
        if (IsGrounded) coyoteTimeCounter = coyoteTime;
        else coyoteTimeCounter -= Time.deltaTime;
        if (!isAiming && Input.GetKeyDown(jumpKey)) jumpBufferCounter = jumpBufferTime;
        else jumpBufferCounter -= Time.deltaTime;
    }

    void HandleTrashPickup()
    {
    
        if (!isAiming &&
            Input.GetKeyDown(downKey) &&
            holdingTrash == null)
        {
            TryPickupTrash();
        }

        if (holdingTrash != null && Input.GetKeyDown(throwKey))
        {
            isChargingThrow = true;
            throwChargeTimer = 0f;
        }

        if (Input.GetKey(throwKey) && isChargingThrow)
        {
            throwChargeTimer += Time.deltaTime;

            if (throwChargeTimer > maxChargeTime)
                throwChargeTimer = maxChargeTime;
        }

        if (Input.GetKeyUp(throwKey) && isChargingThrow)
        {
            float chargeRatio = throwChargeTimer / maxChargeTime;
            float finalForce = Mathf.Lerp(
                minThrowForce,
                maxThrowForce,
                chargeRatio
            );

            if (chargeRatio <= throwSplitChargeRatio)
                PlayShortThrowAnimation();
            else
                PlayLongThrowAnimation();

            ThrowTrash(finalForce);

            isChargingThrow = false;
            throwChargeTimer = 0f;
        }
    }

    void TryPickupTrash() {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, pickupRange, trashLayer);
        if (hit == null) return;
        Trash trash = hit.GetComponent<Trash>();
        if (trash == null || trash.state != TrashState.Ground) return;
        holdingTrash = trash;
        trash.state = TrashState.Held;
        Rigidbody2D trashRb = trash.GetComponent<Rigidbody2D>();
        if (trashRb != null) { trashRb.linearVelocity = Vector2.zero; trashRb.simulated = false; }
        Collider2D trashCol = trash.GetComponent<Collider2D>();
        if (trashCol != null) {
            Physics2D.IgnoreCollision(playerCollider, trashCol, true);
            trashCol.enabled = true;
        }
        trash.transform.SetParent(holdPoint);
        trash.transform.localPosition = Vector3.zero;
    }

    void ThrowTrash(float finalForce) {
        if (holdingTrash == null) return;

        float throwCost = maxStamina / 3f;
        if (stamina < throwCost) return;

        stamina -= throwCost;
        if (stamina < 0f) stamina = 0f;

        Trash trash = holdingTrash;
        holdingTrash = null;
        trash.state = TrashState.Flying;
        trash.transform.SetParent(null);

        Collider2D trashCol = trash.GetComponent<Collider2D>();
        if (trashCol != null) {
            // 플레이어 자신의 몸체와 부딪혀 튕겨 떨어지지 않도록 무시 유지
            Physics2D.IgnoreCollision(playerCollider, trashCol, true);
            trashCol.enabled = true;
        }

        Rigidbody2D trashRb = trash.GetComponent<Rigidbody2D>();
        if (trashRb != null) {
            trashRb.simulated = true;
            trashRb.linearVelocity = Vector2.zero;
            
            // 바라보는 방향 및 상향 추진력 부여
            Vector2 dir = lastMoveDirection != Vector2.zero ? lastMoveDirection.normalized : (spriteFacesRight ? Vector2.right : Vector2.left);
            Vector2 throwVector = (dir + Vector2.up * 0.35f).normalized * finalForce;
            trashRb.AddForce(throwVector, ForceMode2D.Impulse);
        }
    }

    void PlayShortThrowAnimation() {
        if (playerAnimator == null) return;
        playerAnimator.SetTrigger(shortThrowTriggerName);
        StartCoroutine(ForceReturnToIdle(0.5f));
    }

    void PlayLongThrowAnimation() {
        if (playerAnimator == null) return;
        playerAnimator.SetTrigger(longThrowTriggerName);
        StartCoroutine(ForceReturnToIdle(0.8f));
    }

    IEnumerator ForceReturnToIdle(float delay) {
        yield return new WaitForSeconds(delay);
        if (playerAnimator == null) yield break;
        playerAnimator.ResetTrigger(shortThrowTriggerName);
        playerAnimator.ResetTrigger(longThrowTriggerName);
        if (!isAiming && !isRolling && !isStunned && isAlive) {
            playerAnimator.SetBool(runBoolName, false);
            playerAnimator.Play(idleStateName, 0, 0f);
        }
    }

    IEnumerator ThrowTrashAfterDelay(float finalForce, float delay) {
        yield return new WaitForSeconds(delay);
        ThrowTrash(finalForce);
    }

    void HandleJumpAnimation() {
        if (playerAnimator == null) return;
        bool isJumpingUp = !IsGrounded && rb.linearVelocity.y > 0.1f;
        if (isRolling || isStunned || isAiming) isJumpingUp = false;
        playerAnimator.SetBool(jumpBoolName, isJumpingUp);
    }

    void PlayKnockRecoverAnimation() {
        if (playerAnimator == null) return;
        playerAnimator.SetTrigger(knockRecoverTriggerName);
    }

    void SetRollAnimation(bool value) {
        if (playerAnimator == null) return;
        playerAnimator.SetBool(rollBoolName, value);
    }

    void SetRunAnimation(bool value) {
        if (playerAnimator == null) return;
        playerAnimator.SetBool(runBoolName, value);
    }

    void HandleFallAnimation() {
        if (playerAnimator == null) return;
        int fallState = 0;
        bool isFallingDown = isFalling && !IsGrounded && rb.linearVelocity.y < -0.1f;
        if (isFallingDown) {
            float h = fallStartY - transform.position.y;
            fallState = h >= highFallHeight ? 2 : 1;
        }
        if (isRolling || isStunned || isAiming || !isAlive) fallState = 0;
        if (playerAnimator.GetInteger(fallStateParamName) != fallState)
            playerAnimator.SetInteger(fallStateParamName, fallState);
        if (fallState != 0) {
            playerAnimator.SetBool(jumpBoolName, false);
            playerAnimator.SetBool(runBoolName, false);
        }
    }

    void PlayLandAnimation() {
        if (playerAnimator == null) return;
        playerAnimator.SetTrigger(landTriggerName);
    }

    void HandleLandingStun()
    {
        if (isKnockRecovering)
        {
            wasGroundedLastFrame = IsGrounded;
            return;
        }

        // 낙하 시작
        if (!wasGroundedLastFrame &&
            !IsGrounded &&
            rb.linearVelocity.y < 0f &&
            !isFalling)
        {
            isFalling = true;
            fallStartY = transform.position.y;
        }

        // 착지
        if (!wasGroundedLastFrame &&
            IsGrounded &&
            isFalling)
        {
            float fallHeight =
                fallStartY - transform.position.y;

            // 높은 낙하
            if (fallHeight >= highFallHeight)
            {
                PlayLandAnimation();

                ApplyLandingStun(
                    highLandStunTime,
                    highLandKnockback
                );
            }
            // 중간 낙하
            else if (fallHeight >= mediumFallHeight)
            {
                PlayLandAnimation();

                ApplyLandingStun(
                    mediumLandStunTime,
                    mediumLandKnockback
                );
            }
            // 낮은 낙하
            else if (fallHeight >= lowLandMinHeight)
            {
                PlayLandAnimation();
            }

            isFalling = false;
        }

        wasGroundedLastFrame = IsGrounded;
    }

    void ApplyLandingStun(float stunTime, float knockbackForce) {
        isStunned = true;
        stunTimer = stunTime;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(Vector2.up * knockbackForce, ForceMode2D.Impulse);
    }

    bool HandleRunAndRollInput(
    KeyCode key,
    Vector2 direction,
    ref float lastTapTime)
    {
        // 달리던 키를 뗀 순간부터 0.5초 계산 시작
        if (Input.GetKeyUp(key) &&
            isRunning &&
            runningKey == key)
        {
            isRunning = false;
            waitingForRollInput = true;
            rollInputDeadline = Time.time + rollChainTime;
        }

        // 0.5초가 지나면 구르기 입력 기회 종료
        if (waitingForRollInput &&
            Time.time > rollInputDeadline)
        {
            waitingForRollInput = false;
            rollInputDeadline = -1f;
        }

        // 키를 누른 순간이 아니면 아래는 실행하지 않음
        if (!Input.GetKeyDown(key))
            return false;

        // 달리던 키를 뗀 후 0.5초 안에 같은 키를 다시 누르면 구르기
        if (waitingForRollInput &&
            runningKey == key &&
            Time.time <= rollInputDeadline &&
            stamina >= rollStaminaCost)
        {
            waitingForRollInput = false;
            rollInputDeadline = -1f;

            StartRoll(direction, key);
            return true;
        }

        // 같은 방향키를 빠르게 두 번 누르면 달리기
        if (Time.time - lastTapTime <= doubleTapTime)
        {
            isRunning = true;
            runningKey = key;

            waitingForRollInput = false;
            rollInputDeadline = -1f;

            lastTapTime = -10f;
        }
        else
        {
            // 첫 번째 입력
            isRunning = false;
            lastTapTime = Time.time;
        }

        return false;
    }

    void IgnoreTrashCollision(bool ignore)
    {
        if (playerCollider == null)
            return;

        Trash[] trashObjects =
            FindObjectsByType<Trash>(FindObjectsSortMode.None);

        foreach (Trash trash in trashObjects)
        {
            if (trash == null)
                continue;

            Collider2D[] trashColliders =
                trash.GetComponentsInChildren<Collider2D>(true);

            foreach (Collider2D trashCollider in trashColliders)
            {
                if (trashCollider == null)
                    continue;

                Physics2D.IgnoreCollision(
                    playerCollider,
                    trashCollider,
                    ignore
                );
            }
        }
    }
    void StartRoll(Vector2 direction, KeyCode key)
    {
        isRolling = true;
        isRunning = false;

        waitingForRollInput = false;
        rollInputDeadline = -1f;

        rollTimer = rollTime;
        rollDirection = direction.normalized;
        lastRollKey = key;

        // 구르기 중 쓰레기 통과
        IgnoreTrashCollision(true);

        SetRollAnimation(true);

        if (playerAnimator != null)
            playerAnimator.Play("Roll", 0, 0f);

        UpdateFacingDirection(direction.x);

        stamina -= rollStaminaCost;

        if (stamina < 0f)
            stamina = 0f;

        rb.linearVelocity = new Vector2(
            rollDirection.x * rollSpeed,
            rb.linearVelocity.y
        );
    }

    void HandleRoll()
    {
        rollTimer -= Time.deltaTime;

        rb.linearVelocity = new Vector2(
            rollDirection.x * rollSpeed,
            rb.linearVelocity.y
        );

        if (rollTimer <= 0f)
        {
            isRolling = false;
            isRunning = true;
            runningKey = lastRollKey;

            lastRollEndTime = Time.time;

            SetRollAnimation(false);

            // 구르기 종료 후 쓰레기와 다시 충돌
            IgnoreTrashCollision(false);

            rb.linearVelocity = new Vector2(
                rollDirection.x * runSpeed,
                rb.linearVelocity.y
            );
        }
    }

    void HandleMoveMode() {
        float dir = 0f;
        if (Input.GetKey(leftKey)) dir -= 1f;
        if (Input.GetKey(rightKey)) dir += 1f;
        if (dir < 0f) lastMoveDirection = Vector2.left;
        else if (dir > 0f) lastMoveDirection = Vector2.right;
        UpdateFacingDirection(dir);

        if (HandleRunAndRollInput(
            leftKey,
            Vector2.left,
            ref lastLeftTapTime))
        {
            return;
        }

        if (HandleRunAndRollInput(
            rightKey,
            Vector2.right,
            ref lastRightTapTime))
        {
            return;
        }

        bool isMoving = dir != 0f;
        if (isMoving && isRunning && stamina > 0f) {
            stamina -= staminaDrain * Time.deltaTime;
            if (stamina <= 0f) { stamina = 0f; isRunning = false; }
        } else {
            stamina += staminaRecover * Time.deltaTime;
            if (stamina > maxStamina) stamina = maxStamina;
        }

        bool shouldPlayRun =
            isMoving &&
            isRunning &&
            IsGrounded &&
            stamina > 0f;

        SetRunAnimation(shouldPlayRun);
        float currentSpeed = isMoving ? (isRunning ? runSpeed : moveSpeed) : 0f;
        if (rb != null && rb.simulated) rb.linearVelocity = new Vector2(dir * currentSpeed, rb.linearVelocity.y);

        if (Input.GetKeyDown(downKey) && IsGrounded && !isDroppingThrough && StandingPlatform != null &&
            StandingPlatform.gameObject.layer == LayerMask.NameToLayer("OneWayPlatform"))
            StartCoroutine(DropThroughPlatform());

        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
        {
            if (rb != null && rb.simulated)
            {
                rb.linearVelocity =
                    new Vector2(rb.linearVelocity.x, jumpForce);
            }

            
            isHoldingJump = true;

            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
        }

        if (Input.GetKeyDown(aimKey) && holdingTrash == null) EnterAim();
    }

    void SetSniperAimAnimation(bool value) {
        if (playerAnimator == null) return;
        playerAnimator.SetBool(sniperAimBoolName, value);
    }

    void HandleAimMode() {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        float h = 0f, v = 0f;
        if (Input.GetKey(leftKey)) h -= 1f;
        if (Input.GetKey(rightKey)) h += 1f;
        if (Input.GetKey(jumpKey)) v += 1f;
        if (Input.GetKey(downKey)) v -= 1f;

        Vector2 aimInput = new Vector2(h, v).normalized;
        float accel, decel;
        if (activeWeapon != null && activeWeapon.weaponType == WeaponType.MachineGun) {
            accel = crosshairAcceleration * 0.4f;
            decel = crosshairDeceleration * 0.4f;
        } else {
            accel = crosshairAcceleration * 1.5f;
            decel = crosshairDeceleration * 1.5f;
        }

        if (aimInput.magnitude > 0f) {
            crosshairVelocity += aimInput * accel * Time.deltaTime;
            crosshairVelocity = Vector2.ClampMagnitude(crosshairVelocity, crosshairMaxSpeed);
        } else {
            crosshairVelocity = Vector2.MoveTowards(crosshairVelocity, Vector2.zero, decel * Time.deltaTime);
        }
        crosshairVelocity = Vector2.ClampMagnitude(crosshairVelocity, crosshairMaxSpeed * 1.5f);

        if (crosshairObj != null) {
            float distance = Vector2.Distance(transform.position, crosshairObj.transform.position);
            float currentSpeedMultiplier = 1f;
            if (distance < proximityThreshold) {
                float t = 1f - (distance / proximityThreshold);
                currentSpeedMultiplier = Mathf.Lerp(1f, maxSpeedMultiplier, t);
            }

            // 복원
            Vector2 prevOffset = recoilOffset;
            recoilOffset = Vector2.Lerp(recoilOffset, Vector2.zero, recoilReturnSpeed * Time.deltaTime);
            crosshairObj.transform.position += (Vector3)(crosshairVelocity * currentSpeedMultiplier * Time.deltaTime + (recoilOffset - prevOffset));

            // 경계
            if (Camera.main != null) {
                Vector3 viewPos = Camera.main.WorldToViewportPoint(crosshairObj.transform.position);
                viewPos.x = Mathf.Clamp(viewPos.x, 0.03f, 0.97f);
                viewPos.y = Mathf.Clamp(viewPos.y, 0.03f, 0.97f);
                crosshairObj.transform.position = Camera.main.ViewportToWorldPoint(viewPos);
            }
        }

        if (rb != null) rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (activeWeapon != null) {
            if (activeWeapon.weaponType == WeaponType.MachineGun && crosshairObj != null) {
                if (Input.GetKey(aimKey) && !isReloading && isMachineGunReadyToFire)
                    RotateMachineGunUI(activeWeapon.rotationSpeed);
            }

            if (activeWeapon.weaponType == WeaponType.MachineGun) {
                if (!isMachineGunReadyToFire && Input.GetKeyUp(aimKey)) {
                    isMachineGunReadyToFire = true;
                } else if (isMachineGunReadyToFire && Input.GetKeyUp(aimKey) && !isReloading) {
                    ExitAim();
                    if (currentAmmo < activeWeapon.maxAmmo) StartCoroutine(ReloadRoutine());
                    return;
                }
            }

            bool isFireTriggered = false;
            if (activeWeapon.weaponType == WeaponType.MachineGun) {
                if (isMachineGunReadyToFire && Input.GetKey(aimKey)) isFireTriggered = true;
            } else {
                if (Input.GetKeyDown(aimKey)) isFireTriggered = true;
            }

            if (isFireTriggered && Time.time >= nextFireTime && !isReloading) {
                nextFireTime = Time.time + activeWeapon.fireRate;
                Fire();
            }
        }
    }

    void ApplySnappyGravity()
    {
        if (rb.linearVelocity.y < 0f)
        {
            rb.linearVelocity +=
                Vector2.up *
                Physics2D.gravity.y *
                (fallMultiplier - 1f) *
                Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0f && !isHoldingJump)
        {
            rb.linearVelocity +=
                Vector2.up *
                Physics2D.gravity.y *
                (lowJumpMultiplier - 1f) *
                Time.deltaTime;
        }
    }

    void EnterAim()
    {
        if (isReloading) return;

        
        isHoldingJump = false;

        isAiming = true;
        isMachineGunReadyToFire = false;

        crosshairVelocity = Vector2.zero;
        recoilOffset = Vector2.zero;

        if (activeWeapon != null &&
            activeWeapon.weaponType == WeaponType.Sniper)
        {
            SetSniperAimAnimation(true);
        }

        if (crosshairObj != null)
        {
            crosshairObj.transform.position = transform.position;
            crosshairObj.SetActive(true);
        }
    }

    public void ExitAim() {
        isAiming = false;
        SetSniperAimAnimation(false);
        if (crosshairObj != null) crosshairObj.SetActive(false);
    }

    public void RotateMachineGunUI(float speed) {
        if (crosshairObj != null) {
            Transform rotGroup = crosshairObj.transform.Find("RotationGroup");
            if (rotGroup != null) rotGroup.Rotate(Vector3.forward * speed * Time.deltaTime);
            else crosshairObj.transform.Rotate(Vector3.forward * speed * Time.deltaTime);
        }
    }

    public void FireShotAtPoint(Vector2 firePos, int damage = 1) {
        float effectiveRadius = hitRadius;
        if (activeWeapon != null && activeWeapon.weaponType == WeaponType.MachineGun)
            effectiveRadius = Mathf.Max(hitRadius, 0.45f);

        // 1. 들고 있는 쓰레기 위치 정밀 조준 검사 (모든 플레이어 대상)
        PlayerController[] allPlayers = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
        foreach (PlayerController p in allPlayers) {
            if (p != null && p.holdingTrash != null && p.holdingTrash.CanExplode) {
                float trashDist = Vector2.Distance(firePos, p.holdingTrash.transform.position);
                if (trashDist <= Mathf.Max(effectiveRadius, 0.8f)) {
                    Trash trashToExplode = p.holdingTrash;
                    p.holdingTrash = null;
                    trashToExplode.Explode();
                    return;
                }
            }
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(firePos, effectiveRadius);

        // 2. 필드의 쓰레기(바닥/날아감/들고있음) 피격 검사
        foreach (Collider2D hit in hits) {
            if (hit != null) {
                Trash trash = hit.GetComponent<Trash>();
                if (trash == null) trash = hit.GetComponentInParent<Trash>();

                if (trash != null && trash.state != TrashState.Exploded && trash.CanExplode) {
                    PlayerController holder = trash.GetComponentInParent<PlayerController>();
                    if (holder != null) {
                        holder.holdingTrash = null;
                    }
                    trash.Explode();
                    return;
                }
            }
        }

        // 3. 캐릭터 본체 피격 검사 (총기 기본 데미지)
        if (targetHealth != null) {
            float playerDist = Vector2.Distance(firePos, targetHealth.transform.position);
            if (playerDist <= effectiveRadius) {
                targetHealth.TakeDamage(damage);
                return;
            }
        }

        foreach (Collider2D hit in hits) {
            if (hit != null) {
                PlayerHealth ph = hit.GetComponentInParent<PlayerHealth>();
                if (ph != null && ph != GetComponent<PlayerHealth>()) {
                    ph.TakeDamage(damage);
                    return;
                }
            }
        }

        // 4. 상자(LootBox) 피격 검사
        foreach (Collider2D hit in hits) {
            if (hit != null) {
                LootBox box = hit.GetComponentInParent<LootBox>();
                if (box != null) {
                    box.BreakBox();
                    return;
                }
            }
        }
    }

    void Fire() {
        int damage = 1;
        if (activeWeapon != null) {
            switch (activeWeapon.weaponType) {
                case WeaponType.Sniper:     damage = 4; break;
                case WeaponType.Revolver:   damage = 2; break;
                case WeaponType.MachineGun: damage = 1; break;
            }
        }
        if (shootParticle != null) shootParticle.Play();
        FireShotAtPoint(GetCrosshairPosition(), damage);
        if (activeWeapon == null) return;

        if (activeWeapon.weaponType == WeaponType.MachineGun) {
            currentAmmo--;
            Vector2 recoil = new Vector2(Random.Range(-0.25f, 0.25f), Random.Range(0.45f, 0.85f));
            recoilOffset += recoil;
            recoilOffset = Vector2.ClampMagnitude(recoilOffset, maxRecoilOffset);
            if (crosshairObj != null) crosshairObj.transform.position += (Vector3)recoil;
            if (currentAmmo <= 0) { ExitAim(); StartCoroutine(ReloadRoutine()); }
        }

        if (activeWeapon.weaponType == WeaponType.Revolver) {
            currentAmmo--;
            if (crosshairObj != null) {
                RevolverCrosshair revUi = crosshairObj.GetComponent<RevolverCrosshair>();
                if (revUi != null) revUi.UpdateAmmoVisual(currentAmmo);
            }
            if (currentAmmo <= 0) { ExitAim(); StartCoroutine(ReloadRoutine()); }
        }

        if (activeWeapon.weaponType == WeaponType.Sniper) {
            currentAmmo--;
            ExitAim();
            if (crosshairPieces != null && currentAmmo >= 0 && currentAmmo < crosshairPieces.Length)
                if (crosshairPieces[currentAmmo] != null) crosshairPieces[currentAmmo].SetActive(false);
            if (currentAmmo <= 0) StartCoroutine(ReloadRoutine());
        }
    }

    private IEnumerator ReloadRoutine() {
        isReloading = true;
        float elapsed = 0f;
        if (reloadGaugeImage != null) {
            Transform parent = reloadGaugeImage.transform.parent;
            if (parent != null && parent.GetComponent<Canvas>() == null) {
                parent.gameObject.SetActive(true);
            }
            reloadGaugeImage.gameObject.SetActive(true);
            reloadGaugeImage.fillAmount = 0f;
        }
        while (elapsed < reloadDuration) {
            elapsed += Time.deltaTime;
            if (reloadGaugeImage != null) reloadGaugeImage.fillAmount = elapsed / reloadDuration;
            yield return null;
        }
        if (reloadGaugeImage != null) {
            reloadGaugeImage.fillAmount = 1f;
            reloadGaugeImage.gameObject.SetActive(false);
            Transform parent = reloadGaugeImage.transform.parent;
            if (parent != null && parent.GetComponent<Canvas>() == null) {
                parent.gameObject.SetActive(false);
            }
        }
        if (activeWeapon != null) {
            if (activeWeapon.weaponType == WeaponType.Sniper) {
                currentAmmo = 6;
                if (crosshairPieces != null)
                    foreach (GameObject piece in crosshairPieces)
                        if (piece != null) piece.SetActive(true);
            } else {
                currentAmmo = activeWeapon.maxAmmo;
                if (activeWeapon.weaponType == WeaponType.Revolver && crosshairObj != null) {
                    RevolverCrosshair revUi = crosshairObj.GetComponent<RevolverCrosshair>();
                    if (revUi != null) revUi.UpdateAmmoVisual(currentAmmo);
                }
            }
        }
        isReloading = false;
    }

    void SetDeathUI(bool showDeathImage, bool showArrow) {
        if (deathImageObject != null) deathImageObject.SetActive(showDeathImage);
        if (respawnArrowObject != null) respawnArrowObject.SetActive(showArrow);
    }

    void UpdateGroundCheck() {
        Collider2D hit = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, platformLayer);
        IsGrounded = hit != null;
        StandingPlatform = hit;
    }

    public void Die() {
        if (!isAlive || isRespawning) return;
        isAlive = false;
        StartCoroutine(DeathRespawnRoutine());
    }

    IEnumerator DeathRespawnRoutine() {
        isRespawning = true;
        ExitAim();
        if (isRolling)
        {
            IgnoreTrashCollision(false);
        }
        isRolling = false; isChargingThrow = false; isStunned = false;
        isAiming = false; isKnockRecovering = false;

        if (rb != null) { rb.linearVelocity = Vector2.zero; rb.simulated = false; }
        if (playerCollider != null) playerCollider.enabled = false;

        if (playerAnimator != null) {
            playerAnimator.SetBool(runBoolName, false);
            playerAnimator.SetBool(rollBoolName, false);
            playerAnimator.SetBool(jumpBoolName, false);
            playerAnimator.SetBool(sniperAimBoolName, false);
            playerAnimator.SetInteger(fallStateParamName, 0);
            playerAnimator.ResetTrigger(landTriggerName);
            playerAnimator.ResetTrigger(shortThrowTriggerName);
            playerAnimator.ResetTrigger(longThrowTriggerName);
            playerAnimator.ResetTrigger(knockRecoverTriggerName);
            playerAnimator.SetTrigger(deathTriggerName);
        }

        PlayerController targetPlayer = null;
        if (targetHealth != null) targetPlayer = targetHealth.GetComponent<PlayerController>();

        GameObject arrowToTurnOn = null;
        if (gameObject.name.Contains("PC_2")) {
            if (respawnArrowObject != null && respawnArrowObject.name.Contains("Right")) arrowToTurnOn = respawnArrowObject;
            else if (targetPlayer != null && targetPlayer.respawnArrowObject != null && targetPlayer.respawnArrowObject.name.Contains("Right")) arrowToTurnOn = targetPlayer.respawnArrowObject;
        } else {
            if (respawnArrowObject != null && respawnArrowObject.name.Contains("Left")) arrowToTurnOn = respawnArrowObject;
            else if (targetPlayer != null && targetPlayer.respawnArrowObject != null && targetPlayer.respawnArrowObject.name.Contains("Left")) arrowToTurnOn = targetPlayer.respawnArrowObject;
        }
        if (arrowToTurnOn == null && targetPlayer != null) arrowToTurnOn = targetPlayer.respawnArrowObject;

        if (arrowToTurnOn != null) {
            arrowToTurnOn.SetActive(true);
            RectTransform rect = arrowToTurnOn.GetComponent<RectTransform>();
            if (rect != null) rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, 150f);
        }

        if (deathImageObject != null) {
            Vector3 worldPos = transform.position + new Vector3(0f, 2.8f, 0f);
            if (deathImageObject.GetComponent<RectTransform>() != null && Camera.main != null)
                deathImageObject.transform.position = Camera.main.WorldToScreenPoint(worldPos);
            else deathImageObject.transform.position = worldPos;
            deathImageObject.SetActive(true);
        }

        yield return new WaitForSeconds(3.0f);
        if (deathImageObject != null) deathImageObject.SetActive(false);

        if (statMenuUIObject != null) {
            Vector3 worldPos = transform.position + new Vector3(0f, 3.3f, 0f);
            if (statMenuUIObject.GetComponent<RectTransform>() != null && Camera.main != null)
                statMenuUIObject.transform.position = Camera.main.WorldToScreenPoint(worldPos);
            else statMenuUIObject.transform.position = worldPos;
            statMenuUIObject.SetActive(true);
        }

        Respawn();
        isRespawning = false;
    }

    public void UpdateRespawnPosition(Vector3 newPos) {
        respawnPosition = newPos;
    }

    public void Respawn() {
        isAlive = true;
        if (rb != null) { rb.simulated = true; rb.linearVelocity = Vector2.zero; }
        if (playerCollider != null) playerCollider.enabled = true;
        transform.position = respawnPosition;
        if (visualRoot != null) visualRoot.SetActive(true);
        if (visualRenderer != null) visualRenderer.enabled = true;
        if (playerHealth != null) playerHealth.ResetHP();
        if (respawnArrowObject != null) respawnArrowObject.SetActive(false);
        if (targetHealth != null) {
            PlayerController targetPlayer = targetHealth.GetComponent<PlayerController>();
            if (targetPlayer != null && targetPlayer.respawnArrowObject != null)
                targetPlayer.respawnArrowObject.SetActive(false);
        }
        if (deathImageObject != null) deathImageObject.SetActive(false);
        if (playerAnimator != null) {
            playerAnimator.SetBool(runBoolName, false);
            playerAnimator.SetBool(rollBoolName, false);
            playerAnimator.SetBool(jumpBoolName, false);
            playerAnimator.SetBool(sniperAimBoolName, false);
            playerAnimator.SetInteger(fallStateParamName, 0);
            playerAnimator.Play(idleStateName, 0, 0f);
        }
    }

    public void CompleteTuningSelection() { }

    public void FireMachineGunPoints() {
        if (machineGunHitPoints == null) return;
        foreach (Transform hitPoint in machineGunHitPoints) {
            if (hitPoint != null) FireShotAtPoint(hitPoint.position, 1);
        }
    }

    public void ApplyRecoil(float force) {
        Vector2 recoilDir = (lastMoveDirection == Vector2.right) ? Vector2.left : Vector2.right;
        if (rb != null) rb.AddForce(recoilDir * force, ForceMode2D.Impulse);
    }
}
