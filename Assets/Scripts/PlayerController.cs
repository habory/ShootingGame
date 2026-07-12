using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour {
    [Header("이동키")]
    public KeyCode leftKey = KeyCode.A;
    public KeyCode rightKey = KeyCode.D;
    public KeyCode jumpKey = KeyCode.W;
    public KeyCode downKey = KeyCode.S;    // 조준 시 아래 이동

    [Header("조준")]
    public KeyCode aimKey = KeyCode.Space;

    [Header("이동")]
    public float moveSpeed = 6f;
    public float jumpForce = 24f;
    public float runSpeed = 10f;
    public bool isTeleporting = false;

    [Header("캐릭터 방향")]
    public SpriteRenderer visualRenderer;

    // 원본 스프라이트가 오른쪽을 보고 있으면 true
    // 원본 스프라이트가 왼쪽을 보고 있으면 false
    public bool spriteFacesRight = true;

    [Header("스태미나")]
    public float maxStamina = 100f;
    public float stamina = 100f;
    public float staminaDrain = 25f;
    public float staminaRecover = 20f;


    [Header("사망 UI / 리스폰")]
    public GameObject deathImageObject;
    public GameObject respawnArrowObject;

    public float deathImageTime = 1.5f;
    public float respawnWaitTime = 5f;

    public GameObject visualRoot;

    private bool isRespawning = false;
    private Collider2D playerCollider;

    [Header("스태미나 UI")]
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

    [Header("점프 애니메이션")]
    public string jumpBoolName = "Jump";

    [Header("대시")]
    public float doubleTapTime = 0.3f;

    private float lastLeftTapTime = -1f;
    private float lastRightTapTime = -1f;
    private bool isRunning = false;

    [Header("바닥 체크")]
    public Transform groundCheckPoint;
    public float groundCheckRadius = 0.15f;
    public LayerMask platformLayer;

    [Header("죽음 애니메이션")]
    public string deathTriggerName = "Death";
    public float deathAnimationTime = 0.8f;
    public string idleStateName = "Idle";

    private bool isDeathAnimating = false;

    [Header("넉백 회복 애니메이션")]
    public string knockRecoverTriggerName = "KnockRecover";
    public float knockRecoverLockTime = 0.8f;

    private bool isKnockRecovering = false;

    [Header("착지 반동")]
    public float mediumFallHeight = 4f;
    public float highFallHeight = 8f;

    // 스턴 시간
    public float mediumLandStunTime = 0.3f;
    public float highLandStunTime = 0.8f;

    // 넉백 세기 추가
    public float mediumLandKnockback = 2f;
    public float highLandKnockback = 5f;

    private bool wasGroundedLastFrame = false;
    private float fallStartY;
    private bool isFalling = false;

    private bool isStunned = false;
    private float stunTimer = 0f;

    [Header("낙하 애니메이션")]
    public Animator playerAnimator;
    public string fallStateParamName = "FallState";

    public float lowLandMinHeight = 0.5f;
    public string landTriggerName = "Land";
    

    [Header("달리기 애니메이션")]
    public string runBoolName = "Run";

    [Header("구르기 애니메이션")]
    public string rollBoolName = "Roll";

    [Header("쓰레기 던지기 애니메이션")]
    public string shortThrowTriggerName = "ShortThrow";
    public string longThrowTriggerName = "LongThrow";

    [Range(0f, 1f)]
    public float throwSplitChargeRatio = 0.55f;

    [Header("조준 / 발사")]
    public GameObject crosshairPrefab;
    public PlayerHealth targetHealth;  // Inspector에서 상대 플레이어 연결
    public float hitRadius = 0.5f;     // 조준점 판정 범위

    private float aimEnteredTime = 0f;

    [Header("저격 애니메이션")]
    public string sniperAimBoolName = "SniperAim";
   

    [Header("조준경 UI 조각들 (6개)")]
    public GameObject[] crosshairPieces;

    [Header("무기별 크로스헤어 프리팹")]
    [SerializeField] public GameObject sniperCrosshairPrefab;    // 스나이퍼용
    [SerializeField] public GameObject revolverCrosshairPrefab;  // 리볼버용
    [SerializeField] public GameObject machineGunCrosshairPrefab;// 머신건용

    //-------------------------------------

    [Header("조준 관성")]
    public float crosshairMaxSpeed = 12f;     // 과녁 최대 속도
    public float crosshairAcceleration = 40f; // 과녁 가속도
    public float crosshairDeceleration = 25f; // 과녁 감속도 (관성: 낮을수록 미끄러짐)
    private Vector2 crosshairVelocity = Vector2.zero; // 내부 속도 계산용

    [Header("근접 조준 가속")]
    public float proximityThreshold = 4f;
    public float maxSpeedMultiplier = 1.6f;

    [Header("플랫포머 조작감")]
    public float coyoteTime = 0.15f;       // 코요태 타임 유예 시간
    private float coyoteTimeCounter;       // 코요태 타이머
    public float jumpBufferTime = 0.15f;   // 점프 버퍼 선입력 시간
    private float jumpBufferCounter;       // 점프 버퍼 타이머

    [Header("라운즈 스타일 점프")]
    [Tooltip("떨어질때 중력 배수 설정")]
    public float fallMultiplier = 3.5f;
    [Tooltip("w 누르는 길이만큼 점프")]
    public float lowJumpMultiplier = 3f;

    //-------------------------------------
    [Header("쓰레기")]
    public KeyCode throwKey = KeyCode.Space;

    [Header("쓰레기 던지기")]
    public float minThrowForce = 8f;
    public float maxThrowForce = 18f;
    public float maxChargeTime = 1.2f;

    private bool isChargingThrow = false;
    private float throwChargeTimer = 0f;

    public float shortThrowReleaseDelay = 0.12f;

    private Vector2 lastMoveDirection = Vector2.right;

    [Header("쓰레기 줍기")]
    public Transform holdPoint;
    public float pickupRange = 1.2f;
    public LayerMask trashLayer;

    private Trash holdingTrash;

    public float throwForce = 12f;
    public float throwUpForce = 4f;

    [Header("발판")]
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
    

    //-----------------------------

    [Header("무기 시스템 연동")]
    public WeaponData activeWeapon;
    public int currentAmmo;

    [Header("머신건 연사 컴포넌트")]
    public Transform machineGunUiGroup;
    public Transform[] machineGunHitPoints;
    private float nextFireTime = 0f;

    public void EquipNewWeapon(WeaponData newWeapon) {
        activeWeapon = newWeapon;

        // 1. 기존 조준경 오브젝트 삭제
        if (crosshairObj != null) {
            Destroy(crosshairObj);
        }

        if (newWeapon.weaponType == WeaponType.Sniper) {
            crosshairPrefab = sniperCrosshairPrefab;
            currentAmmo = 6;
        }
        else if (newWeapon.weaponType == WeaponType.Revolver) {
            crosshairPrefab = revolverCrosshairPrefab;
            currentAmmo = newWeapon.maxAmmo;
        }
        else if (newWeapon.weaponType == WeaponType.MachineGun) {
            crosshairPrefab = machineGunCrosshairPrefab;
            currentAmmo = newWeapon.maxAmmo;
        }

        if (crosshairPrefab != null) {
            crosshairObj = Instantiate(crosshairPrefab);
            crosshairObj.SetActive(false);
        }
    }
    public Vector2 GetCrosshairPosition() => crosshairObj.transform.position;

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
        respawnPosition = transform.position;

        playerCollider = GetComponent<Collider2D>();

        playerHealth = GetComponent<PlayerHealth>();

        if (playerAnimator == null)
        {
            playerAnimator = GetComponent<Animator>();
        }

        playerLayerIndex = LayerMask.NameToLayer(playerLayerName);
        oneWayPlatformLayerIndex = LayerMask.NameToLayer(oneWayPlatformLayerName);

        Debug.Log(playerLayerIndex);
        Debug.Log(oneWayPlatformLayerIndex);
    }

    void Start() {
        if (crosshairPrefab != null) {
            crosshairObj = Instantiate(crosshairPrefab);
            crosshairObj.SetActive(false);
        }
        
        WeaponData defaultSniper = new WeaponData();
        defaultSniper.weaponType = WeaponType.Sniper;
        defaultSniper.weaponName = "기본 스나이퍼";
        defaultSniper.fireRate = 0.5f;

        EquipNewWeapon(defaultSniper);

        SetDeathUI(false, false);
    }

    public void AddMoveSpeed(float amount)
    {
        moveSpeed += amount;
    }

    public void AddJumpForce(float amount)
    {
        jumpForce += amount;
    }

    void Update() {
        if (isTeleporting) {
            if (rb != null) {
                rb.linearVelocity = Vector2.zero;
            }
            return;
        }

        if (!isAlive)
            return;

        UpdateGroundCheck();
        HandleLandingStun();
        HandleJumpAnimation();
        HandleFallAnimation();
        HandleTimers();

        if (isStunned)
        {
            stunTimer -= Time.deltaTime;

            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                rb.linearVelocity.y
            );

            if (stunTimer <= 0f)
            {
                isStunned = false;
                isKnockRecovering = false;
            }

            UpdateStaminaBar();
            return;
        }

        HandleTrashPickup();

        if (isRolling)
        {
            SetRunAnimation(false);
            HandleRoll();
            UpdateStaminaBar();
            return;
        }

        if (isAiming)
        {
            SetRunAnimation(false);
            HandleAimMode();
        }
        else
        {
            HandleMoveMode();
        }

        if (!isAiming)
            ApplySnappyGravity();

        UpdateStaminaBar();
    }
    System.Collections.IEnumerator DropThroughPlatform()
    {
        isDroppingThrough = true;

        Collider2D playerCollider = GetComponent<Collider2D>();
        Collider2D platform = StandingPlatform;

        Physics2D.IgnoreCollision(
            playerCollider,
            platform,
            true);

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, -5f);

        yield return new WaitForSeconds(dropThroughTime);

        if (platform != null)
        {
            Physics2D.IgnoreCollision(
                playerCollider,
                platform,
                false);
        }

        isDroppingThrough = false;
    }

    void UpdateFacingDirection(float dir)
    {
        if (visualRenderer == null)
            return;

        if (dir > 0f)
        {
            // 오른쪽으로 갈 때
            visualRenderer.flipX = !spriteFacesRight;
        }
        else if (dir < 0f)
        {
            // 왼쪽으로 갈 때
            visualRenderer.flipX = spriteFacesRight;
        }
    }

    public void ApplyExplosionHit(Vector2 explosionPosition, float knockbackForce, float stunTime)
    {
        if (!isAlive)
            return;

        ExitAim();

        isRolling = false;
        isRunning = false;
        isChargingThrow = false;

        isStunned = true;
        isKnockRecovering = true;

        stunTimer = Mathf.Max(stunTime, knockRecoverLockTime);

        PlayKnockRecoverAnimation();

        Vector2 knockbackDir =
            ((Vector2)transform.position - explosionPosition).normalized;

        if (knockbackDir == Vector2.zero)
            knockbackDir = Vector2.up;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(knockbackDir * knockbackForce, ForceMode2D.Impulse);
    }
    //스테미나 값=막대 길이로 변환─────────────────────────
    void UpdateStaminaBar()
    {
        if (staminaFill == null || staminaFill.Length < 3)
            return;

        float oneBar = maxStamina / 3f;

        for (int i = 0; i < 3; i++)
        {
            if (staminaFill[i] == null)
                continue;

            float value = stamina - (oneBar * i);
            value = Mathf.Clamp(value, 0f, oneBar);

            staminaFill[i].fillAmount = value / oneBar;
        }

        if (staminaUIRoot != null)
        {
            staminaUIRoot.gameObject.SetActive(stamina < maxStamina);
        }
    }
    // ── 조작감 개선 타이머 연산 ─────────────────────────────
    void HandleTimers() {
        if (IsGrounded) coyoteTimeCounter = coyoteTime;
        else coyoteTimeCounter -= Time.deltaTime;

        if (!isAiming && Input.GetKeyDown(jumpKey)) jumpBufferCounter = jumpBufferTime;
        else jumpBufferCounter -= Time.deltaTime;
    }
    // ── 쓰레기 줍기 모드 ─────────────────────────────
    void HandleTrashPickup() {
        // 아래 키를 누르면 주변 쓰레기를 주움
        if (Input.GetKeyDown(downKey)) {
            if (holdingTrash == null) {
                TryPickupTrash(); //
            }
        }

        if (holdingTrash != null && Input.GetKeyDown(throwKey)) {
            isChargingThrow = true;
            throwChargeTimer = 0f;
        }

        // 던지기 키를 누르고 있는 동안 충전 연산
        if (Input.GetKey(throwKey) && isChargingThrow) {
            throwChargeTimer += Time.deltaTime;

            if (throwChargeTimer > maxChargeTime)
                throwChargeTimer = maxChargeTime;
        }

        // 던지기 키를 떼면 던짐
        if (Input.GetKeyUp(throwKey) && isChargingThrow)
        {
            float chargeRatio = throwChargeTimer / maxChargeTime;

            float finalForce = Mathf.Lerp(
                minThrowForce,
                maxThrowForce,
                chargeRatio
            );

            if (chargeRatio <= throwSplitChargeRatio)
            {
                PlayShortThrowAnimation();
            }
            else
            {
                PlayLongThrowAnimation();
            }

            ThrowTrash(finalForce);

            isChargingThrow = false;
            throwChargeTimer = 0f;
        }
    }
    void TryPickupTrash()
    {
        Collider2D hit = Physics2D.OverlapCircle(
            transform.position,
            pickupRange,
            trashLayer
        );

        if (hit == null)
            return;

        Trash trash = hit.GetComponent<Trash>();

        if (trash == null)
            return;

        if (trash.state != TrashState.Ground)
            return;

        holdingTrash = trash;
        trash.state = TrashState.Held;

        Rigidbody2D trashRb = trash.GetComponent<Rigidbody2D>();
        if (trashRb != null)
        {
            trashRb.linearVelocity = Vector2.zero;
            trashRb.simulated = false;
        }

        Collider2D trashCol = trash.GetComponent<Collider2D>();
        if (trashCol != null)
            trashCol.enabled = false;

        trash.transform.SetParent(holdPoint);
        trash.transform.localPosition = Vector3.zero;
    }
    // ── 쓰레기 던지기 ──────────────────────────────────────────
    void ThrowTrash(float finalForce)
    {
        float throwCost = maxStamina / 3f;

        if (stamina < throwCost)
        {
            return;
        }

        stamina -= throwCost;

        stamina -= maxStamina / 3f;

        if (stamina < 0f)
            stamina = 0f;

        Trash trash = holdingTrash;
        holdingTrash = null;

        trash.state = TrashState.Flying;

        trash.transform.SetParent(null);

        Collider2D trashCol = trash.GetComponent<Collider2D>();
        if (trashCol != null)
            trashCol.enabled = true;

        Rigidbody2D trashRb = trash.GetComponent<Rigidbody2D>(); //쓰레기 방향키에 따라서 던지는 방향 달라짐
        if (trashRb != null)
        {
            trashRb.simulated = true;
            trashRb.linearVelocity = Vector2.zero;

            Vector2 throwDir = lastMoveDirection.normalized;

            trashRb.AddForce(throwDir * finalForce, ForceMode2D.Impulse);
        }
    }

    void PlayShortThrowAnimation()
    {
        if (playerAnimator == null)
            return;

        playerAnimator.SetTrigger(shortThrowTriggerName);
    }

    void PlayLongThrowAnimation()
    {
        if (playerAnimator == null)
            return;

        playerAnimator.SetTrigger(longThrowTriggerName);
    }
    IEnumerator ThrowTrashAfterDelay(float finalForce, float delay)
{
    yield return new WaitForSeconds(delay);

    ThrowTrash(finalForce);
}
    // 점프 애니메이션
    void HandleJumpAnimation()
    {
        if (playerAnimator == null)
            return;

        bool isJumpingUp =
            !IsGrounded &&
            rb.linearVelocity.y > 0.1f;

        if (isRolling || isStunned || isAiming)
        {
            isJumpingUp = false;
        }

        playerAnimator.SetBool(jumpBoolName, isJumpingUp);
    }
    //쓰러지고 일어나는 애니메이션
    void PlayKnockRecoverAnimation()
    {
        if (playerAnimator == null)
            return;

        playerAnimator.SetTrigger(knockRecoverTriggerName);
    }
    //죽음 애니메이션
    void PlayDeathAnimation()
    {
        if (playerAnimator == null)
            return;

        playerAnimator.SetTrigger(deathTriggerName);
    }

    //구르기 애니메이션
    void SetRollAnimation(bool value)
    {
        if (playerAnimator == null)
            return;

        playerAnimator.SetBool(rollBoolName, value);
    }
    //뛸때 애니메이션
    void SetRunAnimation(bool value)
    {
        if (playerAnimator == null)
            return;

        playerAnimator.SetBool(runBoolName, value);
    }

    //떨어질때 애니메이션
    void HandleFallAnimation() {
        if (playerAnimator == null)
            return;

        int fallState = 0;

        bool isFallingDown =
            isFalling &&
            !IsGrounded &&
            rb.linearVelocity.y < -0.1f;

        if (isFallingDown) {
            float currentFallHeight = fallStartY - transform.position.y;

            if (currentFallHeight >= highFallHeight) {
                fallState = 2;
            }
            else {
                fallState = 1;
            }
        }

        if (isRolling || isStunned || isAiming || !isAlive) {
            fallState = 0;
        }

        if (playerAnimator.GetInteger(fallStateParamName) != fallState) {
            playerAnimator.SetInteger(fallStateParamName, fallState);
        }

        if (fallState != 0) {
            playerAnimator.SetBool(jumpBoolName, false);
            playerAnimator.SetBool(runBoolName, false);
        }
    }

    void PlayLandAnimation()
    {
        if (playerAnimator == null)
            return;

        playerAnimator.SetTrigger(landTriggerName);
    }
    // 낙하시 넉백
    void HandleLandingStun()
    {
        if (isKnockRecovering)
        {
            wasGroundedLastFrame = IsGrounded;
            return;
        }

        if (!wasGroundedLastFrame && !IsGrounded && rb.linearVelocity.y < 0f && !isFalling)
        {
            isFalling = true;
            fallStartY = transform.position.y;
        }

        if (!wasGroundedLastFrame && IsGrounded && isFalling)
        {
            float fallHeight = fallStartY - transform.position.y;

            if (fallHeight >= highFallHeight)
            {
                ApplyLandingStun(highLandStunTime, highLandKnockback);
            }
            else if (fallHeight >= mediumFallHeight)
            {
                PlayLandAnimation();
                ApplyLandingStun(mediumLandStunTime, mediumLandKnockback);
            }
            else if (fallHeight >= lowLandMinHeight)
            {
                PlayLandAnimation();
            }

            isFalling = false;
        }

        wasGroundedLastFrame = IsGrounded;
    }

  
    void ApplyLandingStun(float stunTime, float knockbackForce)
    {
        isStunned = true;
        stunTimer = stunTime;

        rb.linearVelocity = Vector2.zero;

        rb.AddForce(Vector2.up * knockbackForce, ForceMode2D.Impulse);
    }
    // 구르기
    void StartRoll(Vector2 direction, KeyCode key)
    {
        isRolling = true;
        rollTimer = rollTime;
        rollDirection = direction.normalized;
        lastRollKey = key;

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
            lastRollEndTime = Time.time;

            SetRollAnimation(false);

            rb.linearVelocity = new Vector2(
                rollDirection.x * runSpeed,
                rb.linearVelocity.y
            );
        }
    }

    // ── 이동 모드 ──────────────────────────────────────────
    void HandleMoveMode()
    {
        float dir = 0f;

        if (Input.GetKey(leftKey))
            dir -= 1f;

        if (Input.GetKey(rightKey))
            dir += 1f;

        if (dir < 0f)
            lastMoveDirection = Vector2.left;
        else if (dir > 0f)
            lastMoveDirection = Vector2.right;

        UpdateFacingDirection(dir);

        if (Input.GetKeyDown(leftKey))
        {
            if (Time.time - lastRollEndTime <= rollChainTime &&
                lastRollKey == leftKey &&
                stamina >= rollStaminaCost)
            {
                StartRoll(Vector2.left, leftKey);
                return;
            }

            if (Time.time - lastLeftTapTime <= doubleTapTime &&
                stamina >= rollStaminaCost)
            {
                StartRoll(Vector2.left, leftKey);
                return;
            }

            lastLeftTapTime = Time.time;
        }

        if (Input.GetKeyDown(rightKey))
        {
            if (Time.time - lastRollEndTime <= rollChainTime &&
                lastRollKey == rightKey &&
                stamina >= rollStaminaCost)
            {
                StartRoll(Vector2.right, rightKey);
                return;
            }

            if (Time.time - lastRightTapTime <= doubleTapTime &&
                stamina >= rollStaminaCost)
            {
                StartRoll(Vector2.right, rightKey);
                return;
            }

            lastRightTapTime = Time.time;
        }

        bool isMoving = dir != 0f;

        if (isMoving && stamina > 0f)
        {
            isRunning = true;
            stamina -= staminaDrain * Time.deltaTime;

            if (stamina <= 0f)
            {
                stamina = 0f;
                isRunning = false;
            }
        }
        else
        {
            isRunning = false;

            stamina += staminaRecover * Time.deltaTime;

            if (stamina > maxStamina)
                stamina = maxStamina;
        }

        bool shouldPlayRun = isMoving &&IsGrounded && stamina > 0f;

        SetRunAnimation(shouldPlayRun);

        float currentSpeed = isMoving ? runSpeed : 0f;

        if (rb != null && rb.simulated)
        {
            rb.linearVelocity = new Vector2(
                dir * currentSpeed,
                rb.linearVelocity.y
            );
        }

        if (Input.GetKeyDown(downKey) &&
            IsGrounded &&
            !isDroppingThrough &&
            StandingPlatform != null &&
            StandingPlatform.gameObject.layer == LayerMask.NameToLayer("OneWayPlatform"))
        {
            StartCoroutine(DropThroughPlatform());
        }

        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
        {
            if (rb != null && rb.simulated)
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    jumpForce
                );
            }

            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
        }

        if (Input.GetKeyDown(aimKey) && holdingTrash == null)
            EnterAim();
    }


    void SetSniperAimAnimation(bool value)
    {
        if (playerAnimator == null)
            return;

        playerAnimator.SetBool(sniperAimBoolName, value);
    }


    void HandleAimMode() {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        // 1. 과녁 입력 값 계산
        float h = 0f, v = 0f;
        if (Input.GetKey(leftKey)) h -= 1f;
        if (Input.GetKey(rightKey)) h += 1f;
        if (Input.GetKey(jumpKey)) v += 1f;
        if (Input.GetKey(downKey)) v -= 1f;

        Vector2 aimInput = new Vector2(h, v).normalized;

        if (aimInput.magnitude > 0f) {
            crosshairVelocity += aimInput * crosshairAcceleration * Time.deltaTime;
            crosshairVelocity = Vector2.ClampMagnitude(crosshairVelocity, crosshairMaxSpeed);
        }
        else {
            crosshairVelocity = Vector2.MoveTowards(crosshairVelocity, Vector2.zero, crosshairDeceleration * Time.deltaTime);
        }

        crosshairVelocity = Vector2.ClampMagnitude(crosshairVelocity, crosshairMaxSpeed * 1.5f);

        if (crosshairObj != null) {
            float distance = Vector2.Distance(transform.position, crosshairObj.transform.position);
            float currentSpeedMultiplier = 1f;

            if (distance < proximityThreshold) {
                float t = 1f - (distance / proximityThreshold);
                currentSpeedMultiplier = Mathf.Lerp(1f, maxSpeedMultiplier, t);
            }

            crosshairObj.transform.position += (Vector3)crosshairVelocity * currentSpeedMultiplier * Time.deltaTime;
        }

        if (rb != null) {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

        if (activeWeapon != null) {
            bool isFireTriggered = false;

            if (activeWeapon.weaponType == WeaponType.MachineGun) {
                if (Input.GetKey(aimKey)) {
                    isFireTriggered = true;
                }
            }
            else {
                if (Input.GetKeyDown(aimKey)) {
                    isFireTriggered = true;
                }
            }

            if (isFireTriggered && Time.time >= nextFireTime) {
                nextFireTime = Time.time + activeWeapon.fireRate;

                Fire();
            }
        }
    }
    void ApplySnappyGravity() {
        if (rb.linearVelocity.y < 0) {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetKey(jumpKey)) {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
    }

    void EnterAim()
    {
        isAiming = true;
        crosshairVelocity = Vector2.zero;
        aimEnteredTime = Time.time;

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

    public void ExitAim()
    {
        isAiming = false;

        SetSniperAimAnimation(false);

        if (crosshairObj != null)
            crosshairObj.SetActive(false);
    }

    public void RotateMachineGunUI(float speed) {
        if (crosshairObj != null) {
            Transform rotGroup = crosshairObj.transform.Find("RotationGroup");
            if (rotGroup != null) {
                rotGroup.Rotate(Vector3.forward * speed * Time.deltaTime);
            }
            else {
                crosshairObj.transform.Rotate(Vector3.forward * speed * Time.deltaTime);
            }
        }
    }
    public void FireMachineGunPoints() {
        foreach (Transform hitPoint in machineGunHitPoints) {
            if (hitPoint != null) FireShotAtPoint(hitPoint.position);
        }
    }
    public void ApplyRecoil(float force) {
        Vector2 recoilDir = (lastMoveDirection == Vector2.right) ? Vector2.left : Vector2.right;
        rb.AddForce(recoilDir * force, ForceMode2D.Impulse);
    }

    public void FireShotAtPoint(Vector2 firePos) {
        if (targetHealth != null) {
            if (Vector2.Distance(firePos, targetHealth.transform.position) <= hitRadius)
                targetHealth.TakeDamage(1);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(firePos, hitRadius);

        foreach (Collider2D hit in hits) {
            if (hit != null) {
                Trash trash = hit.GetComponent<Trash>();
                if (trash != null) {
                    trash.Explode();
                    return;
                }
            }
        }

        foreach (Collider2D hit in hits) {
            if (hit != null) {
                LootBox box = hit.GetComponent<LootBox>();
                if (box != null) {
                    box.BreakBox();
                    return;
                }
            }
        }
    }
    void Fire() {
        // 사격 처리
        FireShotAtPoint(GetCrosshairPosition());

        if (activeWeapon == null) return;

        if (activeWeapon.weaponType == WeaponType.MachineGun) {
            currentAmmo--;

            RotateMachineGunUI(720f);

            float recoilForce = 5f; // 반동 세기
            Vector2 recoil = new Vector2(Random.Range(-recoilForce, recoilForce), recoilForce);
            crosshairVelocity += recoil;

            if (currentAmmo <= 0) {
                ExitAim();
                currentAmmo = activeWeapon.maxAmmo;
            }
        }

        // 리볼버 비주얼 차감 연동
        if (activeWeapon.weaponType == WeaponType.Revolver) {
            currentAmmo--;
            if (crosshairObj != null) {
                RevolverCrosshair revUi = crosshairObj.GetComponent<RevolverCrosshair>();
                if (revUi != null) {
                    revUi.UpdateAmmoVisual(currentAmmo);
                }
            }
            if (currentAmmo <= 0) {
                ExitAim();
                currentAmmo = activeWeapon.maxAmmo;
            }
        }

        // 스나이퍼 기존 발사
        if (activeWeapon.weaponType == WeaponType.Sniper)
        {
            currentAmmo--;

            ExitAim();

            if (crosshairPieces != null && currentAmmo >= 0 && currentAmmo < crosshairPieces.Length)
            {
                if (crosshairPieces[currentAmmo] != null)
                {
                    crosshairPieces[currentAmmo].SetActive(false);
                }
            }

            if (currentAmmo <= 0)
            {
                if (crosshairPieces != null)
                {
                    foreach (GameObject piece in crosshairPieces)
                    {
                        if (piece != null)
                            piece.SetActive(true);
                    }
                }

                currentAmmo = 6;
            }
        }
    }

    void SetDeathUI(bool showDeathImage, bool showArrow)
    {
        if (deathImageObject != null)
            deathImageObject.SetActive(showDeathImage);

        if (respawnArrowObject != null)
            respawnArrowObject.SetActive(showArrow);
    }


    void UpdateGroundCheck() {
        Collider2D hit = Physics2D.OverlapCircle(
            groundCheckPoint.position, groundCheckRadius, platformLayer);
        IsGrounded = hit != null;
        StandingPlatform = hit;
    }

    public void Die()
    {
        if (!isAlive || isRespawning)
            return;

        StartCoroutine(DeathRespawnRoutine());
    }

    IEnumerator DeathRespawnRoutine() {
        isRespawning = true;
        isAlive = false;

        ExitAim();

        isRolling = false;
        isChargingThrow = false;
        isStunned = false;
        isAiming = false;
        isKnockRecovering = false;

        if (rb != null) {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (playerCollider != null) {
            playerCollider.enabled = false;
        }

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

        if (deathImageObject != null) {
            deathImageObject.SetActive(true);
        }

        yield return new WaitForSeconds(deathImageTime);

        if (deathImageObject != null) {
            deathImageObject.SetActive(false);
        }

        if (respawnArrowObject != null) {
            respawnArrowObject.SetActive(true);
        }

        yield return new WaitForSeconds(respawnWaitTime);

        if (respawnArrowObject != null) {
            respawnArrowObject.SetActive(false);
        }

        Respawn();

        isRespawning = false;
    }


    public void Respawn()
    {
        transform.position = respawnPosition;

        if (visualRoot != null)
        {
            visualRoot.SetActive(true);
        }

        if (visualRenderer != null)
        {
            visualRenderer.enabled = true;
        }

        if (playerCollider != null)
        {
            playerCollider.enabled = true;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = true;
        }

        if (playerHealth != null)
        {
            playerHealth.ResetHP();
        }

        isAlive = true;
        isRolling = false;
        isRunning = false;
        isChargingThrow = false;
        isStunned = false;
        isAiming = false;

        if (respawnArrowObject != null)
        {
            respawnArrowObject.SetActive(false);
        }

        if (playerAnimator != null)
        {
            playerAnimator.SetBool(runBoolName, false);
            playerAnimator.SetBool(rollBoolName, false);
            playerAnimator.SetBool(jumpBoolName, false);
            playerAnimator.SetBool(sniperAimBoolName, false);
            playerAnimator.SetInteger(fallStateParamName, 0);

            playerAnimator.Play(idleStateName, 0, 0f);
        }
    }
}
