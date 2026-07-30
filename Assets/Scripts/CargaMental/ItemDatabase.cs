using System.Collections.Generic;
using UnityEngine;

namespace CargaMental
{
    [CreateAssetMenu(menuName = "Carga Mental/Item Database", fileName = "ItemDatabase")]
    public class ItemDatabase : ScriptableObject
    {
        [Header("Items")]
        [Tooltip("All MentalLoadItemData assets available for spawning.")]
        public List<MentalLoadItemData> items = new List<MentalLoadItemData>();

        private MentalLoadItemData _lastReturned;

        /// <summary>
        /// Returns a random item from the database, avoiding returning the same item twice in a row.
        /// Returns null if the list is empty.
        /// </summary>
        public MentalLoadItemData GetRandom()
        {
            if (items == null || items.Count == 0)
                return null;

            if (items.Count == 1)
                return items[0];

            MentalLoadItemData candidate;
            int attempts = 0;
            do
            {
                candidate = items[Random.Range(0, items.Count)];
                attempts++;
            }
            while (candidate == _lastReturned && attempts < 10);

            _lastReturned = candidate;
            return candidate;
        }
    }
}
