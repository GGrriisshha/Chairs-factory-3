using UnityEngine;
using UnityEngine.UIElements;

namespace Chairs.PotionBrewing
{
    public class PotionPathSegmentElement : VisualElement
    {
        private readonly Vector2 _start;
        private readonly Vector2 _end;
        private readonly float _speed;
        private readonly CauldronConfig _config;
        private readonly float _windowSize;

        private bool _confirmed;

        private VisualElement _suggestionElement;
        private VisualElement _progressElement;
        
        private float _progress;
            
        public PotionPathSegmentElement(Vector2 start, Vector2 end, float speed, CauldronConfig config, float windowSize)
        {
            _start = start;
            _end = end;
            _speed = speed;
            _config = config;
            _windowSize = windowSize;

            LoadTemplate();
        }

        private void LoadTemplate()
        {
            var template = Resources.Load<VisualTreeAsset>("Templates/CauldronPotionPathSegmentTemplate");
            var instance = template.CloneTree();
            Add(instance);

            _suggestionElement = instance.Q("suggestion");
            _progressElement = instance.Q("progress");
            
            SetupElements();
        }

        private void SetupElements()
        {
            SetElementsPosition();

            var angle = GetAngle();
            _progressElement.style.rotate = Quaternion.Euler(0, 0, angle);
            _suggestionElement.style.rotate = Quaternion.Euler(0, 0, angle);
            
            SetElementsSize();
        }

        private void SetElementsPosition()
        {
            _progressElement.style.translate = ActualStart;
            _suggestionElement.style.translate = ActualCurrent;
        }        

        private void SetElementsSize()
        {
            var length = GetLength();
            _progressElement.style.width = length * _progress;
            _suggestionElement.style.width = length - length * _progress;
        }
            
        private float GetAngle()
        {
            var actualStart = ActualStart;
            var actualEnd = ActualEnd;
            
            if (Mathf.Approximately(actualStart.x, actualEnd.x))
                return actualEnd.y > actualStart.y ? -90 : 90;
            
            var tan = (actualEnd.y - actualStart.y) / (actualEnd.x - actualStart.x);
            var angle = Mathf.Atan(tan) * Mathf.Rad2Deg;

            if (actualStart.x > actualEnd.x)
                angle += 180;

            return angle;
        }
        
        public Vector2 GetCurrentPosition() => Vector2.Lerp(_start, _end, _progress);
        private float GetLength() => Vector2.Distance(ActualStart, ActualEnd);
        
        private Vector2 TransformPositionToWindow(Vector2 position)
        {
            var positionFromCenter = position + _config.Size * .5f;
            var positionInverted = new Vector2(positionFromCenter.x, _config.Size.y - positionFromCenter.y);
            var scaledPosition = new Vector2(positionInverted.x * _windowSize / _config.Size.x,
                positionInverted.y * _windowSize / _config.Size.y);
            return scaledPosition;
        }

        private Vector2 ActualStart => TransformPositionToWindow(_start);
        private Vector2 ActualEnd => TransformPositionToWindow(_end);
        private Vector2 ActualCurrent => TransformPositionToWindow(GetCurrentPosition());

        public float Move(float progress)
        {
            if (_confirmed)
                return progress;
            
            var newProgress = _progress + progress * _speed / Vector2.Distance(ActualStart, ActualEnd);

            var excess = newProgress >= 1 ? newProgress - 1 : -1;
            
            _progress = Mathf.Clamp(newProgress, 0,1);
            SetElementsSize();
            SetElementsPosition();

            return excess;
        }
        
        public Vector2 Confirm()
        {
            _confirmed = true;
            _suggestionElement.style.display = DisplayStyle.None;
            SetElementsSize();
            return GetCurrentPosition();
        }
    }
}