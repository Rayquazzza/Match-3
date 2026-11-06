using FMODUnity;
using UnityEngine;

namespace Core.Audio
{
    /// <summary>
    /// Une "fiche son" : un asset éditable par le sound designer qui dit quel event FMOD jouer et comment.
    /// Les scripts de gameplay référencent la fiche, jamais l'event directement.
    /// </summary>
    [CreateAssetMenu(menuName = "Audio/Audio Cue", fileName = "Cue_")]
    public class AudioCue : ScriptableObject
    {
        [Tooltip("L'event FMOD à jouer")]
        public EventReference Event;

        [Tooltip("Si coché, le son survit aux changements de scène")]
        public bool Persistent;
    }
}
