using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CargaMental
{
    /// <summary>
    /// Spawns and pools FallingItem instances inside the play area.
    /// GameManager owns the timer and calls UpdateDifficulty(t01) each frame
    /// while Playing, then StartSpawning() / StopSpawning() / ClearAll().
    /// </summary>
    public class ItemSpawner : MonoBehaviour
    {
        // ── Inspector refs ────────────────────────────────────────────────
        [Header("References")]
        [Tooltip("The FallingItem prefab to pool and spawn.")]
        [SerializeField] private FallingItem _prefab;

        [Tooltip("Item database — source of random item data.")]
        [SerializeField] private ItemDatabase _database;

        [Tooltip("RectTransform of the play area (spawn region).")]
        [SerializeField] private RectTransform _playArea;

        [Tooltip("Optional: parent Transform for pooled (inactive) items.")]
        [SerializeField] private Transform _poolParent;

        [Header("Difficulty (set via GameManager)")]
        [Tooltip("DifficultySettings ScriptableObject — read by spawner for ramp values.")]
        [SerializeField] private DifficultySettings _difficulty;

        [Header("Pool")]
        [Tooltip("Number of items pre-allocated in the pool at start.")]
        [SerializeField] private int _initialPoolSize = 10;

        // ── Events ────────────────────────────────────────────────────────

        /// <summary>Raised whenever a new item is activated and sent into the play area.</summary>
        public event Action<FallingItem> OnItemSpawned;

        /// <summary>Raised when an item falls below the play-area bottom (auto-Ignorar).</summary>
        public event Action<FallingItem> OnItemReachedBottom;

        // ── Private state ─────────────────────────────────────────────────
        private readonly List<FallingItem> _pool   = new List<FallingItem>();
        private readonly List<FallingItem> _active = new List<FallingItem>();

        private Canvas _rootCanvas;
        private float  _currentFallSpeed;
        private float  _spawnTimer;
        private bool   _spawning;
        private float  _currentT01;

        // ── Lifecycle ─────────────────────────────────────────────────────
        private void Awake()
        {
            _rootCanvas = GetComponentInParent<Canvas>();
            if (_rootCanvas == null)
                _rootCanvas = FindFirstObjectByType<Canvas>();
        }

        private void Start()
        {
            PrewarmPool(_initialPoolSize);
        }

        private void Update()
        {
            if (!_spawning) return;

            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer <= 0f)
            {
                SpawnOne();
                _spawnTimer = _difficulty != null
                    ? _difficulty.GetSpawnInterval(_currentT01)
                    : 1.8f;
            }
        }

        // ── Public API ────────────────────────────────────────────────────

        /// <summary>
        /// Called by GameManager each frame with normalized round time (0=start, 1=end).
        /// Updates fall speed of all active items and stores interval for next spawn.
        /// </summary>
        public void UpdateDifficulty(float t01)
        {
            _currentT01       = t01;
            _currentFallSpeed = _difficulty != null
                ? _difficulty.GetFallSpeed(t01)
                : 120f;

            // Push updated speed to all currently falling items
            foreach (var item in _active)
                if (item != null && item.gameObject.activeSelf)
                    item.SetFallSpeed(_currentFallSpeed);
        }

        public void StartSpawning()
        {
            _spawning   = true;
            _spawnTimer = 0f; // spawn immediately on first frame
        }

        public void StopSpawning() => _spawning = false;

        /// <summary>Returns all active items to the pool immediately.</summary>
        public void ClearAll()
        {
            // Copy to avoid mutation while iterating
            for (int i = _active.Count - 1; i >= 0; i--)
                ReturnToPool(_active[i]);
        }

        /// <summary>
        /// Called by GameManager after a successful drop — removes the item from the active list.
        /// </summary>
        public void ReturnToPool(FallingItem item)
        {
            if (!_active.Remove(item)) return;

            item.OnReleased      -= HandleItemReleased;
            item.OnReachedBottom -= HandleItemReachedBottom;
            item.Deactivate();

            if (_poolParent != null)
                item.transform.SetParent(_poolParent, false);

            _pool.Add(item);
        }

        // ── Private helpers ───────────────────────────────────────────────

        private void PrewarmPool(int count)
        {
            for (int i = 0; i < count; i++)
                _pool.Add(CreateInstance());
        }

        private FallingItem CreateInstance()
        {
            Transform parent = _poolParent != null ? _poolParent : transform;
            FallingItem item = Instantiate(_prefab, parent);
            item.gameObject.SetActive(false);
            return item;
        }

        private FallingItem GetFromPool()
        {
            FallingItem item;
            if (_pool.Count > 0)
            {
                item = _pool[_pool.Count - 1];
                _pool.RemoveAt(_pool.Count - 1);
            }
            else
            {
                item = CreateInstance();
            }
            return item;
        }

        private void SpawnOne()
        {
            if (_database == null || _playArea == null) return;

            MentalLoadItemData data = _database.GetRandom();
            if (data == null) return;

            FallingItem item = GetFromPool();

            // Place inside the play area for correct fall tracking
            item.transform.SetParent(_playArea, false);

            // Compute play-area bounds in local-space of the play area
            float halfWidth  = _playArea.rect.width  * 0.5f;
            float halfHeight = _playArea.rect.height * 0.5f;

            // Random X within play area width (with margin for item width ~160 px half)
            float itemHalfWidth = 160f;
            float spawnX = UnityEngine.Random.Range(-halfWidth + itemHalfWidth, halfWidth - itemHalfWidth);

            // Spawn at the top of the play area
            float spawnY = halfHeight;

            item.RectTransform.anchoredPosition = new Vector2(spawnX, spawnY);

            // playAreaBottom is the bottom edge in the local-space of the play area
            float playAreaBottom = -halfHeight;

            // Compute current fall speed
            _currentFallSpeed = _difficulty != null ? _difficulty.GetFallSpeed(_currentT01) : 120f;

            item.Init(data, _currentFallSpeed, _rootCanvas, playAreaBottom);

            item.OnReleased      += HandleItemReleased;
            item.OnReachedBottom += HandleItemReachedBottom;

            _active.Add(item);
            OnItemSpawned?.Invoke(item);
        }

        private void HandleItemReleased(FallingItem item, UnityEngine.EventSystems.PointerEventData eventData)
        {
            // Bubble up to GameManager via the item's own event — GameManager subscribed directly
            // so nothing extra needed here. GameManager decides whether to return to pool.
        }

        private void HandleItemReachedBottom(FallingItem item)
        {
            OnItemReachedBottom?.Invoke(item);
        }
    }
}
