using System;
using System.Collections.Generic;
using TMPro;
using Unity.VectorGraphics.Editor;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CargaMental
{
    /// <summary>
    /// Central game-state controller. Owns the 60 s timer, normalized difficulty,
    /// score, and the BackpackType distribution tally.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        // ── State machine ─────────────────────────────────────────────────
        public enum GameState { Idle, Playing, Ended }
        public GameState State { get; private set; } = GameState.Idle;

        // ── Inspector refs ────────────────────────────────────────────────
        [Header("Settings")]
        [SerializeField] private DifficultySettings _difficulty;

        [Header("Systems")]
        [SerializeField] private ItemSpawner _spawner;
        [SerializeField] private HudView     _hudView;

        [Header("Panels")]
        [SerializeField] private GameObject _startPanel;
        [SerializeField] private GameObject _gamePanel;
        [SerializeField] private GameObject _endGamePanel;
        [SerializeField] private EndGamePanel _endGameController;

        [Header("Start Panel")]
        [Tooltip("TMP label on the Start panel showing the score from the last completed round.")]
        [SerializeField] private TextMeshProUGUI _lastScoreText;

        [Header("Backpacks")]
        [SerializeField] private Backpack[] _backpacks;

        // ── Private state ─────────────────────────────────────────────────
        private float  _elapsed;
        private int    _score;
        private readonly Dictionary<BackpackType, int> _tally = new Dictionary<BackpackType, int>();

        // Track which items we've subscribed to (so we can unsubscribe safely)
        private readonly HashSet<FallingItem> _subscribedItems = new HashSet<FallingItem>();

        // ── Lifecycle ─────────────────────────────────────────────────────
        private void Awake()
        {
            // Initialise tally
            foreach (BackpackType type in Enum.GetValues(typeof(BackpackType)))
                _tally[type] = 0;
        }

        private void Start()
        {
            if (_spawner != null)
            {
                _spawner.OnItemSpawned      += OnItemSpawned;
                _spawner.OnItemReachedBottom += OnItemReachedBottom;
            }

            ShowStartPanel();
        }

        private void Update()
        {
            if (State != GameState.Playing) return;

            _elapsed += Time.deltaTime;
            float roundDuration = _difficulty != null ? _difficulty.roundDuration : 60f;
            float remaining     = Mathf.Max(0f, roundDuration - _elapsed);
            float t01           = Mathf.Clamp01(_elapsed / roundDuration);

            // Drive difficulty into spawner
            _spawner?.UpdateDifficulty(t01);

            // Update HUD
            _hudView?.SetTime(remaining);

            // End condition
            if (_elapsed >= roundDuration)
                EndGame();
        }

        // ── Public API ────────────────────────────────────────────────────

        public void StartGame()
        {
            if (State == GameState.Playing) return;

            _elapsed = 0f;
            _score   = 0;
            foreach (BackpackType type in Enum.GetValues(typeof(BackpackType)))
                _tally[type] = 0;

            _hudView?.SetScore(0);
            _hudView?.SetTime(_difficulty != null ? _difficulty.roundDuration : 60f);

            _startPanel?.SetActive(false);
            _endGamePanel?.SetActive(false);
            _gamePanel?.SetActive(true);

            State = GameState.Playing;
            _spawner?.StartSpawning();
        }

        public void EndGame()
        {
            if (State != GameState.Playing) return;

            State = GameState.Ended;
            _spawner?.StopSpawning();
            _spawner?.ClearAll();

            // Unsubscribe any lingering item references
            foreach (var item in _subscribedItems)
            {
                if (item != null)
                {
                    item.OnReleased      -= OnItemReleased;
                    item.OnReachedBottom -= OnItemReachedBottom_Direct;
                }
            }
            _subscribedItems.Clear();

            // Show result
            if (_lastScoreText != null)
                _lastScoreText.text = $"Último score: {_score}";


            AudioManager.Instance.PlaySfx(SFXType.End);
            ShowEndGamePanel();
            _endGameController.SetScore(_tally);

            // Log distribution for future profile screen hook
            //Debug.Log($"[CargaMental] Round ended — Score: {_score}");
            //foreach (var kv in _tally)
            //    Debug.Log($"  {kv.Key}: {kv.Value} item(s)");
        }

        // ── Spawner callbacks ─────────────────────────────────────────────

        private void OnItemSpawned(FallingItem item)
        {
            item.OnReleased += OnItemReleased;
            _subscribedItems.Add(item);
            AudioManager.Instance.PlaySfx(SFXType.Spawn);
        }

        private void OnItemReachedBottom(FallingItem item)
        {
            // Auto-tally as Ignorar (no score awarded)
            _tally[BackpackType.Ignorar]++;
            Debug.Log($"[CargaMental] Item reached bottom → auto-Ignorar ({item.Data?.displayText})");

            UnsubscribeItem(item);
            _spawner?.ReturnToPool(item);
        }

        // ── Drop resolution ───────────────────────────────────────────────

        private void OnItemReleased(FallingItem item, PointerEventData eventData)
        {
            // Test each backpack
            Backpack matched = null;
            foreach (var bp in _backpacks)
            {
                if (bp != null && bp.Contains(eventData.position, null))
                {
                    matched = bp;
                    break;
                }
            }

            if (matched != null)
            {
                // Valid drop — score and tally
                int gained = item.Data != null ? item.Data.weight : 0;
                _score += gained;
                _tally[matched.Type]++;

                _hudView?.SetScore(_score);
                Debug.Log($"[CargaMental] Dropped '{item.Data?.displayText}' → {matched.Type} (+{gained} pts)");

                UnsubscribeItem(item);
                _spawner?.ReturnToPool(item);


                AudioManager.Instance.PlaySfx(SFXType.Drop);
            }
            else
            {
                // No valid drop — item keeps falling (it was reparented to canvas root during drag;
                // return it to the play area so the fall tracking continues correctly)
                item.ReturnToParent();
            }
        }

        // Called when an item that was subscribed directly (not via spawner) reaches bottom
        private void OnItemReachedBottom_Direct(FallingItem item)
        {
            OnItemReachedBottom(item);
        }

        // ── Helpers ───────────────────────────────────────────────────────

        private void UnsubscribeItem(FallingItem item)
        {
            item.OnReleased -= OnItemReleased;
            _subscribedItems.Remove(item);
        }

        public void ShowStartPanel()
        {
            _startPanel?.SetActive(true);
            _gamePanel?.SetActive(false);
            _endGamePanel?.SetActive(false);
        }

        private void ShowEndGamePanel() {
            _startPanel?.SetActive(false);
            _gamePanel?.SetActive(false);
            _endGamePanel?.SetActive(true);
        }
    }
}
