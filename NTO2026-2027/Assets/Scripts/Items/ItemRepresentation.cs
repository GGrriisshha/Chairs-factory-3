using UnityEngine;

namespace Chairs.Items
{
    public class ItemRepresentation : MonoBehaviour
    {
        [SerializeField] private Renderer renderer;

        public Renderer Renderer => renderer;
    }
}