using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatMenu : MonoBehaviour
{
    public PlayerController player1;
    public PlayerController player2;

    public Slider moveSpeedSlider;
    public Slider jumpForceSlider;

    public TMP_Text moveSpeedText;
    public TMP_Text jumpForceText;

    public Button goButton;

    void Start()
    {
        if (player1 == null || player2 == null)
        {
            PlayerController[] players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
            if (players.Length > 0) player1 = players[0];
            if (players.Length > 1) player2 = players[1];
        }

        if (player1 == null || player2 == null)
        {
            Debug.LogWarning("StatMenu: Players not found in the scene.");
            return;
        }

        moveSpeedSlider.minValue = 1;
        moveSpeedSlider.maxValue = 20;

        jumpForceSlider.minValue = 5;
        jumpForceSlider.maxValue = 40;

        moveSpeedSlider.value = player1.moveSpeed;
        jumpForceSlider.value = player1.jumpForce;

        moveSpeedSlider.onValueChanged.AddListener(ChangeMoveSpeed);
        jumpForceSlider.onValueChanged.AddListener(ChangeJumpForce);

        if (goButton != null)
        {
            goButton.onClick.AddListener(OnGoButtonClicked);
        }

        RefreshText();
    }

    void OnGoButtonClicked()
    {
        if (player1 != null) player1.CompleteTuningSelection();
        if (player2 != null) player2.CompleteTuningSelection();

        gameObject.SetActive(false);
    }

    void ChangeMoveSpeed(float value)
    {
        player1.moveSpeed = value;
        player2.moveSpeed = value;
        RefreshText();
    }

    void ChangeJumpForce(float value)
    {
        player1.jumpForce = value;
        player2.jumpForce = value;
        RefreshText();
    }

    void RefreshText()
    {
        moveSpeedText.text = "Move Speed : " + moveSpeedSlider.value.ToString("F1");
        jumpForceText.text = "Jump Force : " + jumpForceSlider.value.ToString("F1");
    }
}