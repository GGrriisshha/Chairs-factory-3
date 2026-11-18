using UIWindows;
using UnityEngine;
using UnityEngine.UIElements;

namespace Chairs.PotionBrewing
{
    public class CauldronUIView : UIWindowView
    {
        private static float MapSize => Screen.height - 160;
        
        private readonly CauldronConfig _config;

        private VisualElement _minigameMap;
        private VisualElement _minigamePointer;

        private Vector2 _pointerPosition;
        private Vector2 PointerPosition
        {
            get => _pointerPosition;
            set
            {
                _pointerPosition = value;
                _minigamePointer.style.translate = GetPositionOnMap(value + _config.Size * .5f);
            }
        }
        
        public CauldronUIView(UIWindowController controller, CauldronConfig config) : 
            base(controller, "", new ConstantValuePositionSetter(20, 20), Vector2.zero)
        {
            _config = config;
        }

        public override void InitContent()
        {
            LoadMainUITemplate();
            LoadAreas();
        }

        private void LoadMainUITemplate()
        {
            var size = MapSize;

            var mainUIInstance = _config.MainUITemplate.Instantiate();
            Content.Add(mainUIInstance);

            _minigameMap = mainUIInstance.Q("minigame-map");
            _minigameMap.style.width = size;
            _minigameMap.style.height = size;
            _minigameMap.style.minWidth = size;
            _minigameMap.style.minHeight = size;
            _minigameMap.style.maxWidth = size;
            _minigameMap.style.maxHeight = size;
            
            _minigamePointer = mainUIInstance.Q("minigame-pointer");

            PointerPosition = Vector2.zero;
        }

        private void LoadAreas()
        {
            foreach (var area in _config.Areas)
            {
                var instance = _config.AreaTemplate.Instantiate();
                var content = instance.Q("area-content");

                var size = area.Max - area.Min;
                size = new Vector2(size.x * MapSize / _config.Size.x,
                    size.y * MapSize / _config.Size.y);

                var centerPosition = GetPositionOnMap(area.Center);
                
                content.style.translate = centerPosition - size * .5f;
                content.style.width = size.x;
                content.style.height = size.y;
                
                _minigameMap.Add(instance);
            }
        }

        private Vector2 GetPositionOnMap(Vector2 position)
        {
            var invertedPosition = new Vector2(position.x, _config.Size.y - position.y);
            var scale = new Vector2(MapSize / _config.Size.x, MapSize / _config.Size.y);
            var scaledPosition = new Vector2(invertedPosition.x * scale.x, invertedPosition.y * scale.y);
            return scaledPosition;
        }
    }
}