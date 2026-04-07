using UnityEngine;

namespace Game.Core
{
    [CreateAssetMenu(fileName = "GravitySettings", menuName = "Game/Gravity Settings")]
    public class GravitySettings : ScriptableObject
    {
        [field: SerializeField] public float GravityStrength { get; private set; } = 20f;
        [field: SerializeField] public float RotationSpeed { get; private set; } = 360f;
        [field: SerializeField] public float GravitySmoothing { get; private set; } = 0.1f;
    }
}
