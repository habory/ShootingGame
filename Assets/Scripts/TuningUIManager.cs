using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TuningUIManager : MonoBehaviour {
    [Header("÷̾")]
    public PlayerController player1;
    public PlayerController player2;

    [Header("UI̴")]
    public Slider accelSlider;
    public Slider decelSlider;

    [Header("UIؽƮ(TMP)")]
    public TextMeshProUGUI accelValueText;
    public TextMeshProUGUI decelValueText;

    void Start() {
        if (player1 == null || player2 == null) {
            PlayerController[] players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
            if (players.Length > 0) player1 = players[0];
            if (players.Length > 1) player2 = players[1];
        }

        if (player1 == null) return;

        // ̴ ۵ ּ,ִ
        accelSlider.minValue = 5f; accelSlider.maxValue = 150f;
        decelSlider.minValue = 5f; decelSlider.maxValue = 100f;

        accelSlider.value = player1.crosshairAcceleration;
        decelSlider.value = player1.crosshairDeceleration;

        accelSlider.onValueChanged.AddListener(OnAccelChanged);
        decelSlider.onValueChanged.AddListener(OnDecelChanged);

        OnAccelChanged(accelSlider.value);
        OnDecelChanged(decelSlider.value);
    }

    void OnAccelChanged(float value) {
        if (player1 != null) player1.crosshairAcceleration = value;
        if (player2 != null) player2.crosshairAcceleration = value;

        if (accelValueText != null) accelValueText.text = $"Acceleration: {value:F1}";
    }

    void OnDecelChanged(float value) {
        if (player1 != null) player1.crosshairDeceleration = value;
        if (player2 != null) player2.crosshairDeceleration = value;

        // ġ  극ũ ʰ  ̲
        if (decelValueText != null) decelValueText.text = $"Deceleration: {value:F1}";
    }
}
