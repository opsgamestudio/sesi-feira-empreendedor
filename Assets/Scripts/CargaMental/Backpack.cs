using UnityEngine;
using UnityEngine.UI;

namespace CargaMental
{
    /// <summary>
    /// Placed on each of the four footer backpack panels.
    /// Handles drop-zone hit-testing and optional hover highlight feedback.
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class Backpack : MonoBehaviour
    {
        // ── Inspector ─────────────────────────────────────────────────────
        [Header("Backpack Type")]
        [Tooltip("Which sorting category this backpack represents.")]
        public BackpackType Type;

        [Header("Highlight Colors")]
        [Tooltip("Normal background color (set at design time, restored after hover).")]
        [SerializeField] private Color _normalColor = Color.white;

        [Tooltip("Tint applied when a dragged item is hovering over this backpack.")]
        [SerializeField] private Color _highlightColor = new Color(1f, 0.92f, 0.4f, 1f);

        // ── Private ───────────────────────────────────────────────────────
        private RectTransform _rectTransform;
        private Image _image;

        // ── Lifecycle ─────────────────────────────────────────────────────
        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _image         = GetComponent<Image>();
            _normalColor   = _image.color;
        }

        // ── Public API ────────────────────────────────────────────────────

        /// <summary>
        /// Returns true if the given screen point is inside this backpack's RectTransform.
        /// Pass camera = null for a Screen-Space Overlay canvas.
        /// </summary>
        public bool Contains(Vector2 screenPoint, Camera cam = null)
        {
            return RectTransformUtility.RectangleContainsScreenPoint(_rectTransform, screenPoint, cam);
        }

        /// <summary>
        /// Toggle highlight tint — call from GameManager during drag to give hover feedback.
        /// </summary>
        public void Highlight(bool on)
        {
            if (_image != null)
                _image.color = on ? _highlightColor : _normalColor;
        }

        /// <summary>
        /// Updates the stored normal color (call after programmatic color assignment).
        /// </summary>
        public void SetNormalColor(Color color)
        {
            _normalColor = color;
            if (_image != null && !IsHighlighted)
                _image.color = color;
        }

        private bool IsHighlighted => _image != null && _image.color == _highlightColor;
    }
}
