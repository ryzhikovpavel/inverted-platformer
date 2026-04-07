using System;
using Framework.Messaging;
using UnityEngine.UIElements;

namespace Game.UI
{
    public class GameScreen : IDisposable
    {
        private readonly DiamondCounterWidget _diamondCounter;

        public ITouchControlsUI[] TouchControllers { get; }
        public event Action OnSettingsClicked;

        public GameScreen(VisualElement root, Messages messages)
        {
            var buttonControls = new ButtonControls(root);
            var joystickControls = new JoystickControls(root);
            TouchControllers = new ITouchControlsUI[] { buttonControls, joystickControls };

            _diamondCounter = new DiamondCounterWidget(root, messages);

            var settingsBtn = root.Q<Button>("settings-toggle-btn");
            settingsBtn?.RegisterCallback<ClickEvent>(OnSettingsBtnClicked);
        }

        public void Dispose()
        {
            _diamondCounter.Dispose();
        }

        private void OnSettingsBtnClicked(ClickEvent evt) => OnSettingsClicked?.Invoke();
    }
}
