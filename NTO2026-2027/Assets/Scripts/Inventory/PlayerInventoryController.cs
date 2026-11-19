using System;
using System.Linq;
using Chairs.Items;
using UIWindows;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Chairs.Inventory
{
    public class PlayerInventoryController : UIWindowController
    {
        private static PlayerInventoryController _instance;
        
        private readonly PlayerInventoryConfig _config;
        private InventoryModel _model;
        private readonly Camera _camera;

        public static Slot PlayerSlot { get; private set; }
        private Transform _playerSlotItemTransform;

        public static event Action<ItemRepresentation> OnPlayerSlotRepresentationChanged;
        
        public PlayerInventoryController(PlayerInventoryConfig config) : base("Inventory")
        {
            _model = new InventoryModel(config);
            _camera = Camera.main;
            _config = config;
        }

        protected override UIWindowView CreateView()
        {
            var view = new InventoryUIView(this, _config, new ConstantValuePositionSetter(960, Screen.height - 20), _model.Slots,
                new Translate(new Length(-50, LengthUnit.Percent), new Length(-100, LengthUnit.Percent)));
            view.InitContent();
            return view;
        }

        public override void Opened()
        {
            _instance = this;
            PreparePlayerSlot();
        }

        public override void Closed()
        {
            PlayerSlot = null;
            _instance = null;
        }

        private void PreparePlayerSlot()
        {
            PrepareRepresentationElements();
            
            PlayerSlot = new Slot();
            PlayerSlot.Changed += PlayerSlotChanged;
            PlayerSlotChanged();
        }

        private void PrepareRepresentationElements()
        {
            _playerSlotItemTransform = new GameObject("Player Slot Representation").transform;
        }
        
        protected override void UpdateLogic()
        {
            UpdatePlayerSlotPosition();
        }

        private void UpdatePlayerSlotPosition()
        {
            if (PlayerSlot.Item == null)
                return;

            var mousePosition = Mouse.current.position.ReadValue();
            
            var ray = _camera.ScreenPointToRay(mousePosition);
            if (Physics.Raycast(ray, out var hit, 1000, _config.PlayerItemPlaneLayerMask))
            {
                _playerSlotItemTransform.position = hit.point;
            }
            else
            {
                var plane = new Plane(Vector3.up, _config.DefaultPlayerItemHeight);
                if (plane.Raycast(ray, out var hitDistance))
                {
                    _playerSlotItemTransform.position = ray.GetPoint(hitDistance);
                }
                else
                {
                    _playerSlotItemTransform.position = Vector3.up * 1000;
                }
            }
        }
        
        private void PlayerSlotChanged()
        {
            ClearRepresentation();
            var instance = SetRepresentation();
            OnPlayerSlotRepresentationChanged?.Invoke(instance);
        }

        private void ClearRepresentation()
        {
            if (_playerSlotItemTransform.childCount == 0)
                return;
            Object.Destroy(_playerSlotItemTransform.GetChild(0).gameObject);
        }

        private ItemRepresentation SetRepresentation()
        {
            return PlayerSlot.Item == null ? null : Object.Instantiate(PlayerSlot.Item.RepresentationPrefab, _playerSlotItemTransform);
        }

        public static (Item, int)[] AddItemsToExcess(params (Item, int)[] items) => _instance._model.AddToExcess(items);
        public static (Item, int)[] RemoveItems(params (Item, int)[] items) => _instance._model.RemoveItems(items);
        public static Item GetFirst(Predicate<Item> predicate) => _instance._model.GetFirst(predicate);
        public static bool HasSpaceForItems(params (Item, int)[] items) => _instance._model.HasSpaceForItems(items);
    }
}