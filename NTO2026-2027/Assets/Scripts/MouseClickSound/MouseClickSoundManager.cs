using UnityEngine;
using UnityEngine.InputSystem;

namespace MouseClickSound
{
    public class MouseClickSoundManager : MonoBehaviour
    {
        [SerializeField] private AudioSource source;
        [SerializeField, Range(0, 2)] private float pitchRange;

        private void Update()
        {
            if (!Mouse.current.leftButton.wasPressedThisFrame && !Mouse.current.rightButton.wasPressedThisFrame)
                return;
            source.pitch = 1 + Random.Range(-pitchRange, pitchRange);
            source.Play();
        }
    }
}