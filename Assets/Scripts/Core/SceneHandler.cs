using System;
using System.Collections.Generic;
using Framework.Messaging;
using Game.Character;
using Game.Diamond;
using Game.Input;
using Game.Systems;
using Game.UI;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

namespace Game.Core
{
    public class SceneHandler : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private GravitySettings gravitySettings;

        [Header("Scene Dependencies")]
        [SerializeField] private CompositeCollider2D platformCollider;
        [SerializeField] private CharacterActor[] characterActors;
        [SerializeField] private Camera mainCamera;
        [SerializeField] private UIDocument uiDocument;

        [Header("Diamonds")]
        [SerializeField] private Tilemap diamondSpawnTilemap;
        [SerializeField] private DiamondActor diamondPrefab;

        private readonly List<IDisposable> _disposables = new();
        private readonly UserInputModel _userInput = new();

        private UserInputSystem _userInputSystem;
        private GravitySystem _gravitySystem;
        private GroundCheckSystem _groundCheckSystem;
        private PlayerMoveSystem _moveSystem;
        private PlayerJumpSystem _jumpSystem;
        private CameraFollowSystem _cameraFollow;

        private Messages _messages;
        private UIController _uiController;

        private void Start()
        {
            _messages = new Messages();
            _disposables.Add(_messages);

            _messages.Register<DiamondCollected>();

            var inputProvider = new InputProvider();
            _disposables.Add(inputProvider);

            _uiController = new UIController(uiDocument, _messages);
            _disposables.Add(_uiController);

            var providers = new List<IInputProvider> { inputProvider };
            foreach (var tc in _uiController.TouchControllers)
                providers.Add(tc.InputProvider);
            _userInputSystem = new UserInputSystem(_userInput, providers);
            _gravitySystem = new GravitySystem(gravitySettings, platformCollider);
            _groundCheckSystem = new GroundCheckSystem();
            _moveSystem = new PlayerMoveSystem(_userInput);
            _jumpSystem = new PlayerJumpSystem(_userInput);
            _cameraFollow = new CameraFollowSystem(mainCamera.transform, characterActors[0].transform);

            foreach (var actor in characterActors)
                _gravitySystem.Initialize(actor);

            var diamondSystem = new DiamondSystem(
                diamondSpawnTilemap,
                diamondPrefab,
                transform,
                platformCollider,
                _messages
            );
            _disposables.Add(diamondSystem);
        }

        private void FixedUpdate()
        {
            _userInputSystem.FixedUpdate();

            foreach (var actor in characterActors)
            {
                _gravitySystem.FixedUpdate(actor);
                _groundCheckSystem.FixedUpdate(actor);
                _moveSystem.FixedUpdate(actor);
                _jumpSystem.FixedUpdate(actor);
            }
        }

        private void LateUpdate()
        {
            _cameraFollow.LateUpdate();
        }

        private void OnDestroy()
        {
            for (var i = _disposables.Count - 1; i >= 0; i--)
                _disposables[i].Dispose();
            _disposables.Clear();
        }
    }
}
