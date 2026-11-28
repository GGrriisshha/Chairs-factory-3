using System;
using Chairs.Interactives;
using UnityEngine;

namespace Chairs.MovingTool
{
    public class MovingTool : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Transform center;
        [SerializeField] private Transform rotationTarget;
        [SerializeField, Min(0)] private float maxDistance;
        [SerializeField] private Outline outline;
        [SerializeField, Range(0, .1f)] private float maxVelocity;
        [SerializeField] private AudioSource movingSource;
        
        public event Action<float> OnChanged;
        
        public void Change(float value) => OnChanged?.Invoke(value);

        public Transform Target => target;
        public Transform Center => center;
        public Transform RotationTarget => rotationTarget;
        public float MaxDistance => maxDistance;
        public Outline Outline => outline;
        public float MaxVelocity => maxVelocity;
        public AudioSource MovingSource => movingSource;
    }
}