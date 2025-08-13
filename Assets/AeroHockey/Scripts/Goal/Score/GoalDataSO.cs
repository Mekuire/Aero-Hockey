using AeroHockey.Audio;
using UnityEngine;

namespace AeroHockey.Goal
{
    [CreateAssetMenu(fileName = "EndMatchSO", menuName = "Score/EndMatchSO")]
    public class GoalDataSO : ScriptableObject
    {
        [field:SerializeField, Min(1)] public int ScoreToWin { get; private set; }
        [field:SerializeField] public AudioClipSO GoalClip { get; private set; }
        [field:SerializeField] public AudioClipSO WinClip { get; private set; }
    }
}
