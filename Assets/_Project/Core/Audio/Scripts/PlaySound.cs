using UnityEngine;

namespace Core.Audio
{
    public class PlaySound : MonoBehaviour
    {
        [SerializeField] private AudioCue _sound;

        private IAudioService _audio;

        private void Start()
        {
            _audio = GameServiceLocator.Get<IAudioService>();
        }

        private void Update()
        {
            //if(Input.GetKeyDown(KeyCode.Space))
            //{
            //    _audio.PlayOneShot(_sound);
            //}
        }
    }

}
