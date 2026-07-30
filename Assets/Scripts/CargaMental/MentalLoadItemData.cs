using UnityEngine;

namespace CargaMental
{
    [CreateAssetMenu(menuName = "Carga Mental/Item", fileName = "NewMentalLoadItem")]
    public class MentalLoadItemData : ScriptableObject
    {
        [Header("Identification")]
        [Tooltip("Unique identifier for this item.")]
        public string id;

        [Header("Display")]
        [TextArea(2, 4)]
        [Tooltip("Text displayed on the falling item card.")]
        public string displayText;

        [Header("Gameplay")]
        [Tooltip("Points awarded (carga managed) when this item is sorted into any backpack.")]
        public int weight = 10;

        [Tooltip("Background tint for the item card. Use light colors for readability.")]
        public Color tint = new Color(0.85f, 0.92f, 1f, 1f);
    }
}
