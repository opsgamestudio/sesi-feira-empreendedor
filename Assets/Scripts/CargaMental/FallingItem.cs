using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace CargaMental
{
    /// <summary>
    /// Placed on each falling mental-load item card.
    /// Handles falling, drag-and-drop, and exposes events for the spawner/GameManager.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class FallingItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        // ── Inspector refs ────────────────────────────────────────────────
        [Header("References")]
        [SerializeField] private Image _backgroundImage;
        [SerializeField] private TextMeshProUGUI _label;

        // ── Public API ────────────────────────────────────────────────────
        public MentalLoadItemData Data { get; private set; }

        /// <summary>Raised when the player releases this item (IEndDragHandler).</summary>
        public event Action<FallingItem, PointerEventData> OnReleased;

        /// <summary>Raised when the item falls below the play-area bottom.</summary>
        public event Action<FallingItem> OnReachedBottom;

        // ── Private state ─────────────────────────────────────────────────
        private RectTransform _rectTransform;
        private CanvasGroup _canvasGroup;
        private Canvas _rootCanvas;
        private RectTransform _rootCanvasRect;

        private float _fallSpeed;
        private bool _isDragging;
        private bool _isActive;          // pooling flag
        private float _playAreaBottom;   // world-Y of the play area's bottom edge (set by spawner)

        private Transform _originalParent;
        private int _originalSiblingIndex;

        // ── Lifecycle ─────────────────────────────────────────────────────
        private void Awake()
        {
            _rectTransform ??= GetComponent<RectTransform>();
            _canvasGroup   ??= GetComponent<CanvasGroup>();
        }

        // ── Public interface ──────────────────────────────────────────────

        /// <summary>
        /// Initialise the item with data and current fall speed.
        /// Call right after retrieving from pool.
        /// </summary>
        public void Init(MentalLoadItemData data, float fallSpeed, Canvas rootCanvas, float playAreaBottom)        {


            _rectTransform ??= GetComponent<RectTransform>();
            _canvasGroup ??= GetComponent<CanvasGroup>();

            Data             = data;
            _fallSpeed       = fallSpeed;
            _rootCanvas      = rootCanvas;
            _rootCanvasRect  = rootCanvas.GetComponent<RectTransform>();
            _playAreaBottom  = playAreaBottom;

            _label.text           = data.displayText;
            _backgroundImage.color = data.tint;

            _isDragging = false;
            _isActive   = true;
            _canvasGroup.alpha          = 1f;
            _canvasGroup.blocksRaycasts = true;
            gameObject.SetActive(true);
        }

        /// <summary>Update fall speed mid-round (called by spawner as difficulty ramps).</summary>
        public void SetFallSpeed(float speed) => _fallSpeed = speed;

        /// <summary>Pool-friendly deactivation — resets state without destroying.</summary>
        public void Deactivate()
        {
            _isActive   = false;
            _isDragging = false;
            OnReleased      = null;
            OnReachedBottom = null;
            gameObject.SetActive(false);
        }

        // ── Internal RectTransform accessor ──────────────────────────────
        public RectTransform RectTransform => _rectTransform ??= GetComponent<RectTransform>();

        // ── Update ────────────────────────────────────────────────────────
        private void Update()
        {
            if (!_isActive || _isDragging) return;

            // Move down
            _rectTransform.anchoredPosition += Vector2.down * (_fallSpeed * Time.deltaTime);

            // Check if item has fallen below the play-area bottom (in anchored-space Y)
            if (_rectTransform.anchoredPosition.y < _playAreaBottom)
            {
                _isActive = false;
                OnReachedBottom?.Invoke(this);
            }
        }

        // ── Drag handlers ─────────────────────────────────────────────────
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!_isActive) return;

            _isDragging          = true;
            _originalParent      = transform.parent;
            _originalSiblingIndex = transform.GetSiblingIndex();

            // Reparent to canvas root so it renders above everything
            transform.SetParent(_rootCanvasRect, true);
            transform.SetAsLastSibling();

            _canvasGroup.blocksRaycasts = false; // allow hit-test on backpacks beneath
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_isDragging) return;

            // Convert screen point to canvas local point
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _rootCanvasRect,
                    eventData.position,
                    eventData.pressEventCamera,   // null for Overlay canvas
                    out Vector2 localPoint))
            {
                _rectTransform.localPosition = localPoint;
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_isDragging) return;

            _isDragging                  = false;
            _canvasGroup.blocksRaycasts  = true;

            OnReleased?.Invoke(this, eventData);
        }

        // ── Internal helpers ──────────────────────────────────────────────

        /// <summary>
        /// Called by GameManager after a successful drop to cleanly remove the item.
        /// </summary>
        public void ReturnToParent()
        {
            if (_originalParent != null)
                transform.SetParent(_originalParent, true); // worldPositionStays=true keeps the visual position
        }
    }
}
