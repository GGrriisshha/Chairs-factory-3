using UIWindows;
using UnityEngine;
using UnityEngine.UIElements;

namespace Chairs.Visiters.ResourcesUI
{
    public class ResourcesUIWindowView : UIWindowView
    {
        private readonly float _tooltipDuration;
        
        private Label _coinsLabel;
        private bool _showingCoinsTooltip;
        private float _coinsTooltipTimer;
        
        private Label _reputationLabel;
        private bool _showingReputationTooltip;
        private float _reputationTooltipTimer;
        
        public ResourcesUIWindowView(UIWindowController controller, float tooltipDuration) : 
            base(controller, "", new ConstantValuePositionSetter(Screen.width, 0), new Translate(new Length(-100, LengthUnit.Percent), 0))
        {
            _tooltipDuration = tooltipDuration;
        }

        public override void InitContent()
        {
            var template = Resources.Load<VisualTreeAsset>("Templates/VisitersResourcesTemplate");
            var instance = template.Instantiate();
            Content.Add(instance);

            _coinsLabel = instance.Q<Label>("coins");
            _reputationLabel = instance.Q<Label>("reputation");

            SetDefaultCoins();
            SetDefaultReputation();

            VisitersManager.CoinsChanged += CoinsChanged;
            VisitersManager.ReputationChanged += ReputationChanged;
        }

        private void CoinsChanged(int newValue, int delta)
        {
            if (delta == 0)
                return;
            _coinsTooltipTimer = 0;
            SetDefaultCoins();
            SetDeltaTooltip(_coinsLabel, delta);
            _showingCoinsTooltip = true;
        }
        
        private void SetDefaultCoins() => _coinsLabel.text = $"Монеты: {VisitersManager.Coins}";

        private void ReputationChanged(int newValue, int delta)
        {
            if (delta == 0)
                return;
            _reputationTooltipTimer = 0;
            SetDefaultReputation();
            SetDeltaTooltip(_reputationLabel, delta);
            _showingReputationTooltip = true;
        }
        
        private void SetDefaultReputation() => _reputationLabel.text = $"Репутация: {VisitersManager.Reputation}";

        private void SetDeltaTooltip(Label label, int delta) =>
            label.text +=
                $"<color={(delta > 0 ? "green" : "red")}>{(delta > 0 ? $"+{delta}" : delta.ToString())}</color>";
        
        public void UpdateTooltips()
        {
            if (_showingCoinsTooltip)
            {
                if (_coinsTooltipTimer >= _tooltipDuration)
                {
                    SetDefaultCoins();
                    _showingCoinsTooltip = false;
                }

                _coinsTooltipTimer += Time.deltaTime;
            }
            
            if (_showingReputationTooltip)
            {
                if (_reputationTooltipTimer >= _tooltipDuration)
                {
                    SetDefaultReputation();
                    _showingReputationTooltip = false;
                }

                _reputationTooltipTimer += Time.deltaTime;
            }
        }
    }
}