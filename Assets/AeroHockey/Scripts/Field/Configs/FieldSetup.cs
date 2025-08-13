using System;
using UnityEngine;

namespace AeroHockey.Field
{
    [Serializable]
    public struct FieldSetup
    {
        [field: SerializeField] public Field FieldPrefab { get; private set; }
        [field: SerializeField] public ParticleSystem HitVFXPrefab { get; private set; }
        [field: Space]
        [field: SerializeField] public Sprite FieldImage { get; private set; }
        [field: Space]
        [field: SerializeField] public Sprite[] BatColorVariations { get; private set; }
        [field: SerializeField] public Sprite[] PuckColorVariations { get; private set; }
    }
}
