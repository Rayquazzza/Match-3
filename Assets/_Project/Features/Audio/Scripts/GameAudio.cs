using Core.Events;
using UnityEngine;
using Core.Audio;

public sealed class GameAudio : MonoBehaviour, IEventListener<SwapPlayed>, IEventListener<PieceCleared>
{

    [Header("Clips")]
    [SerializeField] private AudioCue swapRevertClip;
    [SerializeField] private AudioCue pieceClearClip;
    [SerializeField] private AudioCue swapClip;

    private float _lastClearTime;

    private IAudioService _audio;

    private void OnEnable()
    {
        this.EventStartListening<SwapPlayed>();
        this.EventStartListening<PieceCleared>();
    }

    private void OnDisable()
    {
        this.EventStopListening<SwapPlayed>();
        this.EventStopListening<PieceCleared>();
    }

    private void Start()
    {
        _audio = GameServiceLocator.Get<IAudioService>();
    }

    public void OnEvent(SwapPlayed e)
    {
        Play(e.IsRevert ? swapRevertClip : swapClip);
    }

    public void OnEvent(PieceCleared e)
    {
        if (Time.time - _lastClearTime < 0.04f) return;
        _lastClearTime = Time.time;

        Play(pieceClearClip);
    }

    private void Play(AudioCue clip)
    {
        if (clip != null && _audio != null)
            _audio.PlayOneShot(clip);
    }
}