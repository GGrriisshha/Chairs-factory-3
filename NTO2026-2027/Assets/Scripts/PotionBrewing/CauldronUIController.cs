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

        private CauldronUIView _view;

        public CauldronUIController(CauldronConfig config) : base("cauldron-ui")
        {
            _config = config;
        }

        public override void Opened() => _instance = this;
        public override void Closed() => DeleteInstance();
        
        protected override UIWindowView CreateView()
        {
            _view = new CauldronUIView(this, _config);
            _view.InitContent();
            return _view;
        }

        protected override void UpdateLogic()
        {
            Move(Time.deltaTime * 10);
        }

        public static void AddItems(Item item, int amount) => _instance?._view.AddItems(item, amount);
        public static void Move(float progress) => _instance?._view.Move(progress);
        public static void DeleteInstance() => _instance = null;
        public static void ConfirmFinish() => _instance?._view.ConfirmFinish();
    }
}
