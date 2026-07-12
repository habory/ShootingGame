using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("HP")]
    public int maxHP = 12;

    public int CurrentHP { get; private set; }

    [Header("체력 UI")]
    public Image healthImage;
    public Sprite[] healthSprites;

    [Header("피격 깜빡임")]
    public SpriteRenderer visualRenderer;

    private Color originalColor;
    private PlayerController playerController;

    private bool isDead = false;

    void Awake()
    {
        playerController = GetComponent<PlayerController>();

        if (visualRenderer == null)
        {
            visualRenderer = GetComponent<SpriteRenderer>();
        }

        if (visualRenderer != null)
        {
            originalColor = visualRenderer.color;
        }

        CurrentHP = maxHP;
        UpdateHealthUI();
    }

    public void TakeDamage(int amount)
    {
        if (isDead)
            return;

        if (CurrentHP <= 0)
            return;

        CurrentHP -= amount;

        if (CurrentHP < 0)
            CurrentHP = 0;

        UpdateHealthUI();

        if (CurrentHP > 0)
        {
            StartCoroutine(HitFlash());
        }

        if (CurrentHP <= 0)
        {
            isDead = true;

            if (playerController != null)
            {
                playerController.Die();
            }
            else
            {
                Debug.LogError(gameObject.name + "에 PlayerController가 없습니다.");
            }
        }
    }

    public void ResetHP()
    {
        CurrentHP = maxHP;
        isDead = false;
        UpdateHealthUI();

        if (visualRenderer != null)
        {
            visualRenderer.color = originalColor;
        }
    }

    void UpdateHealthUI()
    {
        if (healthImage == null)
            return;

        if (healthSprites == null || healthSprites.Length == 0)
            return;

        int index = maxHP - CurrentHP;
        index = Mathf.Clamp(index, 0, healthSprites.Length - 1);

        healthImage.sprite = healthSprites[index];
    }

    IEnumerator HitFlash()
    {
        if (visualRenderer == null)
            yield break;

        visualRenderer.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        visualRenderer.color = originalColor;
    }
}