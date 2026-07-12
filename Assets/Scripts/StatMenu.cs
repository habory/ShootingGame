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

    void Start()
    {
        moveSpeedSlider.minValue = 1;
        moveSpeedSlider.maxValue = 20;

        jumpForceSlider.minValue = 5;
        jumpForceSlider.maxValue = 40;

        moveSpeedSlider.value = player1.moveSpeed;
        jumpForceSlider.value = player1.jumpForce;

        moveSpeedSlider.onValueChanged.AddListener(ChangeMoveSpeed);
        jumpForceSlider.onValueChanged.AddListener(ChangeJumpForce);

        RefreshText();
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