using UnityEngine;
using TMPro;

public class SeparationManager : MonoBehaviour
{
    [Header("플레이어")]
    public PlayerController player1;
    public PlayerController player2;

    [Header("설정")]
    public float countdownDuration = 3f;
    public float respawnDelay      = 1f;

    [Header("UI")]
    private bool  isRespawning;

    public void OnInstantKill()
    {
        if (!isRespawning) TriggerDeath();
    }

    void TriggerDeath()
    {
        isRespawning = true;

        player1.Die();
        player2.Die();

        Invoke(nameof(RespawnBoth), respawnDelay);
    }

    void RespawnBoth()
    {
        player1.Respawn();
        player2.Respawn();

        isRespawning = false;
    }
}