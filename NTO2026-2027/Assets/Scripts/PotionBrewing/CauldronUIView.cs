using System;
using System.Collections.Generic;
using System.Linq;
using Chairs.Items;
using UIWindows;
using UnityEngine;
using UnityEngine.UIElements;

namespace Chairs.PotionBrewing
{
    public class CauldronUIView : UIWindowView
    {
        private static float MapSize => Screen.height - 160;
        
        private readonly CauldronConfig _config;
        private readonly List<PotionPathSegmentElement> _path = new List<PotionPathSegmentElement>();
        private int _currentPathMovingIndex;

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

            #if UNITY_EDITOR
            foreach (var potion in _config.Potions)
            {
                _minigameMap.Add(new VisualElement
                {
                    style =
                    {
                        backgroundColor = Color.white,
                        position = Position.Absolute,
                        width = 10,
                        height = 10,
                        translate = GetPositionOnMap(potion.BrewingCenter)
                    }
                });
            }
            #endif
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

        public void AddItems(Item item, int amount)
        {
            if (item is not { IsPotionIngredient: true } || amount <= 0)
                throw new Exception();

            while (_path.Count > _currentPathMovingIndex + 1)
            {
                _minigameMap.Remove(_path[_currentPathMovingIndex + 1]);
                _path.RemoveAt(_currentPathMovingIndex + 1);
            }

            PointerPosition = _path.Count > 0 ? _path[_currentPathMovingIndex].Confirm() : Vector2.zero;
            
            var startPosition = PointerPosition;
            for (var i = 0; i < amount; i++)
            {
                for (var j = 0; j < item.PotionPath.Points.Length - 1; j++)
                {
                    var start = startPosition + item.PotionPath.Points[j];
                    var end = startPosition + item.PotionPath.Points[j + 1];
                    
                    var segmentInstance = new PotionPathSegmentElement(start, end, item.PotionPath.Speed, _config, MapSize);
                    _path.Add(segmentInstance);
                    _minigameMap.Add(segmentInstance);
                }

                startPosition += item.PotionPath.Points.Last();
            }
        }

        public void Move(float progress)
        {
            if (_path.Count == 0)
                return;
            
            var currentElement = _path[_currentPathMovingIndex];
            var excess = currentElement.Move(progress);
            PointerPosition = currentElement.GetCurrentPosition();

            CheckForAreas();
            CheckForZoneLeaving();
            
            if (excess < 0 || _path.Count < _currentPathMovingIndex + 2)
                return;

            PointerPosition = currentElement.Confirm();
            _currentPathMovingIndex++;
        }

        private void CheckForAreas()
        {
            if (_config.Areas.ToList().Exists(a => a.IsInside(PointerPosition + _config.Size * .5f)))
                Finish(true);
        }

        private void CheckForZoneLeaving()
        {
            if (Mathf.Abs(PointerPosition.x) > _config.Size.x * .5f ||
                Mathf.Abs(PointerPosition.y) > _config.Size.y * .5f)
                Finish(true);
        }

        public Item ConfirmFinish()
        {
            return Finish(false);
        }

        private Item Finish(bool lost)
        {
            Item potion = null;
            if (lost)
            {
                Debug.Log("You lost!");
            }
            else
            { 
                potion = CheckForPotions();
                Debug.Log(potion == null
                    ? "You did not brew a potion!"
                    : $"You brewed {potion.Name} ({potion.PotionQuality}% Quality)!");
            }
            UIWindowsParentController.CloseWindow("cauldron-ui");
            return potion;
        }

        private Item CheckForPotions()
        {
            foreach (var potion in _config.Potions)
            {
                var distance = Vector2.Distance(potion.BrewingCenter - _config.Size * .5f, PointerPosition);
                if (distance > potion.BrewingSuccessRadius)
                    continue;
                
                var quality = Mathf.CeilToInt((1 - distance / potion.BrewingSuccessRadius) * 100);
                var copy = new Item(potion)
                {
                    PotionQuality = quality
                };
                return copy;
            }
            
            return null;
        }
    }
}