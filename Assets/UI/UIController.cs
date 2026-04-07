using System;
using Framework.Messaging;
using UnityEngine.UIElements;

namespace Game.UI
{
    public class UIController : IDisposable
    {
        private readonly GameScreen _gameScreen;

        public ITouchControlsUI[] TouchControllers => _gameScreen.TouchControllers;

        public UIController(UIDocument uiDocument, Messages messages)
        {
            var root = uiDocument.rootVisualElement;

            _gameScreen = new GameScreen(root, messages);
            var settings = new SettingsScreen(_gameScreen.TouchControllers, root);
            _gameScreen.OnSettingsClicked += settings.Show;
        }

        public void Dispose()
        {
            _gameScreen.Dispose();
        }
    }
}
