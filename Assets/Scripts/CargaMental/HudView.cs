using TMPro;
using UnityEngine;

namespace CargaMental
{
    /// <summary>
    /// Updates the HUD's score and countdown-timer text labels.
    /// Values are pushed to it by GameManager.
    /// </summary>
    public class HudView : MonoBehaviour
    {
        [Header("HUD Labels")]
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private TextMeshProUGUI _timerText;

        public void SetScore(int score)
        {
            if (_scoreText != null)
                _scoreText.text = $"Score: {score}";
        }

        public void SetTime(float secondsRemaining)
        {
            if (_timerText != null)
                _timerText.text = $"Tempo: {Mathf.CeilToInt(secondsRemaining)}";
        }
    }
}
