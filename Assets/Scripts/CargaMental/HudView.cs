using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
        [SerializeField] private Slider _timerSlider;
        [SerializeField] private Image _timerFill;
        [SerializeField] private Sprite _greenFill;
        [SerializeField] private Sprite _yellowFill;
        [SerializeField] private Sprite _redFill;

        private float _totalTime;

        public void SetScore(int score)
        {
            if (_scoreText != null)
                _scoreText.text = $"Score: {score}";
        }

        public void ResetTime(float totalTime) {
            _totalTime = totalTime;
            SetTime(_totalTime);
        }

        public void SetTime(float secondsRemaining)
        {
            if (_timerText != null)
                _timerText.text = $"{Mathf.CeilToInt(secondsRemaining)}";

            float normalizedTime = Mathf.Clamp01(secondsRemaining / _totalTime);
            _timerSlider.value = normalizedTime;

            UpdateTimeSlider(normalizedTime);
        }

        private void UpdateTimeSlider(float normalizedTime) {

            // Enable the appropriate fill based on the timer percentage
            if ( normalizedTime > 0.5f ) // Green: 50% to 100%
            {
                _timerFill.sprite = _greenFill;
            } else if ( normalizedTime > 0.2f ) // Yellow: 20% to 50%
              {
                _timerFill.sprite = _yellowFill;
            } else // Red: 0% to 20%
              {
                _timerFill.sprite = _redFill;
            }
        }
    }
}
