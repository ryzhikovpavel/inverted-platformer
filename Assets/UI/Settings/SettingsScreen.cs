using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    public class SettingsScreen
    {
        private readonly ITouchControlsUI[] _controllers;
        private ControlType _currentControlType;
        private ControlHand _currentControlHand;

        private readonly VisualElement _container;
        private readonly VisualElement _settingsOverlay;
        private readonly VisualElement _settingsPanel;
        private readonly RadioButtonGroup _controlTypeGroup;
        private readonly RadioButtonGroup _controlHandGroup;

        public SettingsScreen(ITouchControlsUI[] controllers, VisualElement root)
        {
            _controllers = controllers;
            _container = root.Q("settings-container");
            _settingsOverlay = root.Q("settings-overlay");
            _settingsPanel = root.Q("settings-panel");
            _controlTypeGroup = root.Q<RadioButtonGroup>("control-type-group");
            _controlHandGroup = root.Q<RadioButtonGroup>("control-hand-group");

            var closeBtn = root.Q<Button>("settings-close-btn");
            closeBtn?.RegisterCallback<ClickEvent>(_ => Hide());
            _settingsOverlay?.RegisterCallback<PointerDownEvent>(OnOverlayPointerDown);
            _controlTypeGroup?.RegisterValueChangedCallback(OnControlTypeChanged);
            _controlHandGroup?.RegisterValueChangedCallback(OnControlHandChanged);

            LoadSettings();
            ApplySettings();
        }

        public void Show()
        {
            if (_container != null)
                _container.style.display = DisplayStyle.Flex;
            if (_settingsOverlay != null)
                _settingsOverlay.RemoveFromClassList("settings-overlay--hidden");
        }

        public void Hide()
        {
            if (_settingsOverlay != null)
                _settingsOverlay.AddToClassList("settings-overlay--hidden");
            if (_container != null)
                _container.style.display = DisplayStyle.None;
        }

        private void OnOverlayPointerDown(PointerDownEvent evt)
        {
            if (_settingsPanel != null && !_settingsPanel.worldBound.Contains(evt.position))
                Hide();
        }

        private void LoadSettings()
        {
            _currentControlType = (ControlType)PlayerPrefs.GetInt(
                ControlSettingsKeys.ControlType, (int)ControlType.Buttons);
            _currentControlHand = (ControlHand)PlayerPrefs.GetInt(
                ControlSettingsKeys.ControlHand, (int)ControlHand.Right);
        }

        private void ApplySettings()
        {
            if (_controlTypeGroup != null)
                _controlTypeGroup.SetValueWithoutNotify((int)_currentControlType);
            if (_controlHandGroup != null)
                _controlHandGroup.SetValueWithoutNotify((int)_currentControlHand);

            foreach (var controller in _controllers)
            {
                if (controller.ControlType == _currentControlType)
                {
                    controller.IsActive = true;
                }
                else
                {
                    controller.IsActive = false;
                }
                controller.ApplyLayout(_currentControlHand);
            }
        }

        private void OnControlTypeChanged(ChangeEvent<int> evt)
        {
            _currentControlType = (ControlType)evt.newValue;

            foreach (var controller in _controllers)
            {
                if (controller.ControlType == _currentControlType)
                {
                    controller.IsActive = true;
                }
                else
                {
                    controller.IsActive = false;
                }
            }

            PlayerPrefs.SetInt(ControlSettingsKeys.ControlType, (int)_currentControlType);
            PlayerPrefs.Save();
        }

        private void OnControlHandChanged(ChangeEvent<int> evt)
        {
            _currentControlHand = (ControlHand)evt.newValue;

            foreach (var controller in _controllers)
                controller.ApplyLayout(_currentControlHand);

            PlayerPrefs.SetInt(ControlSettingsKeys.ControlHand, (int)_currentControlHand);
            PlayerPrefs.Save();
        }
    }
}
