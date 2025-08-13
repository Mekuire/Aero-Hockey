using UnityEngine;

namespace AeroHockey.Field
{
    [CreateAssetMenu(fileName = "FieldSetupsSO", menuName = "Field/FieldSetupsSO")]
    public class FieldSetupsSO : ScriptableObject
    {
        [field: SerializeField] public FieldSetup[] FieldSetups { get; private set; }
    }
}
