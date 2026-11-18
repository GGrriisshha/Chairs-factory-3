using System;
using Chairs.Items;
using UIWindows;
using UnityEngine;

namespace Chairs.PotionBrewing
{
    public class CauldronUIController : UIWindowController
    {
        private static CauldronUIController _instance;
        
        public static bool IsOpen => _instance != null;
        
        private readonly CauldronConfig _config;
        private readonly MovingTool.MovingTool _movingTool;

        private CauldronUIView _view;

        public CauldronUIController(CauldronConfig config, MovingTool.MovingTool movingTool) : base("cauldron-ui")
        {
            _config = config;
            _movingTool = movingTool;
        }

        public override void Opened()
        {
            _instance = this;
            _movingTool.OnChanged += Move;
        }
        public override void Closed()
        {
            DeleteInstance();
            _movingTool.OnChanged -= Move;
        }

        protected override UIWindowView CreateView()
        {
            _view = new CauldronUIView(this, _config);
            _view.InitContent();
            return _view;
        }
        
        public static void AddItems(Item item, int amount) => _instance?._view.AddItems(item, amount);
        public static void Move(float progress) => _instance?._view.Move(progress);
        public static void DeleteInstance() => _instance = null;
        public static Item ConfirmFinish() => _instance?._view.ConfirmFinish();
    }
}
