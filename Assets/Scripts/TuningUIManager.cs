using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TuningUIManager : MonoBehaviour {
    [Header("조절 대상 플레이어들")]
    public PlayerController player1;
    public PlayerController player2;

    [Header("UI 슬라이더 연결")]
    public Slider accelSlider;
    public Slider decelSlider;

    [Header("UI 텍스트(TMP) 연결")]
    public TextMeshProUGUI accelValueText;
    public TextMeshProUGUI decelValueText;

    void Start() {
        if (player1 == null || player2 == null) {
            PlayerController[] players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
            if (players.Length > 0) player1 = players[0];
            if (players.Length > 1) player2 = players[1];
        }

        if (player1 == null) return;

        // 슬라이더 작동 최소,최대 범위 조정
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

        // 감속 수치가 낮을수록 브레이크가 늦게 잡혀 미끄러지는 관성이 강해짐
        if (decelValueText != null) decelValueText.text = $"Deceleration: {value:F1}";
    }
}
