using System;
using Framework.Messaging;
using Game.Diamond;
using UnityEngine.UIElements;


namespace Game.UI
{
    public class DiamondCounterWidget : IMessageHandler<DiamondCollected>, IDisposable
    {
        private readonly Label _countLabel;
        private readonly IDisposable _subscription;
        private int _count;

        public DiamondCounterWidget(VisualElement root, Messages messages)
        {
            _countLabel = root.Q<Label>("diamond-count-label");
            _subscription = messages.GetSubscriber<DiamondCollected>().Subscribe(this);
        }

        public void Handle(DiamondCollected message)
        {
            _count++;
            _countLabel.text = _count.ToString();
        }

        public void Dispose()
        {
            _subscription?.Dispose();
        }
    }
}
