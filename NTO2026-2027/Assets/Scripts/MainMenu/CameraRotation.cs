using UnityEngine;

namespace MainMenu
{
    public class CameraRotation : MonoBehaviour
    {
        [SerializeField] private float speed;
        private void Update() => transform.Rotate(0, speed * Time.deltaTime, 0);
    }
}