using Items.ScriptableObjects;
using UnityEngine;

namespace Chairs.Items
{
    public class PotionPathDrawer : MonoBehaviour
    {
        #if UNITY_EDITOR
        
        [SerializeField] private ItemConfig item;
        [SerializeField] private bool draw = true;

        private void OnDrawGizmos()
        {
            if (item == null || !item.IsPotionIngredient || !draw)
                return;
            item.Path.DrawGizmos(transform.position);
        }

#endif
    }
}