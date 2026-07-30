using UnityEngine;

namespace CargaMental
{
    [CreateAssetMenu(menuName = "Carga Mental/Difficulty Settings", fileName = "DifficultySettings")]
    public class DifficultySettings : ScriptableObject
    {
        [Header("Round")]
        [Tooltip("Total round duration in seconds.")]
        public float roundDuration = 60f;

        [Header("Fall Speed (UI pixels/second)")]
        [Tooltip("Fall speed at the start of the round.")]
        public float startFallSpeed = 120f;

        [Tooltip("Fall speed at the end of the round.")]
        public float endFallSpeed = 320f;

        [Header("Spawn Interval (seconds)")]
        [Tooltip("Seconds between item spawns at the start of the round.")]
        public float startSpawnInterval = 1.8f;

        [Tooltip("Seconds between item spawns at the end of the round.")]
        public float endSpawnInterval = 0.6f;

        [Header("Difficulty Ramp")]
        [Tooltip("Curve evaluated with t=0..1 (start→end of round) to shape the ramp. Default: ease-in.")]
        public AnimationCurve rampCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        /// <summary>
        /// Returns the fall speed for a given normalized round time (0=start, 1=end).
        /// </summary>
        public float GetFallSpeed(float t01)
        {
            float t = rampCurve.Evaluate(Mathf.Clamp01(t01));
            return Mathf.Lerp(startFallSpeed, endFallSpeed, t);
        }

        /// <summary>
        /// Returns the spawn interval for a given normalized round time (0=start, 1=end).
        /// </summary>
        public float GetSpawnInterval(float t01)
        {
            float t = rampCurve.Evaluate(Mathf.Clamp01(t01));
            return Mathf.Lerp(startSpawnInterval, endSpawnInterval, t);
        }
    }
}
