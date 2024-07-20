using System.Collections.Generic;
using UnityEngine;
using AYellowpaper.SerializedCollections;
using PrimeTween;

public sealed class AudioManager : MonoBehaviour
{
    [SerializeField]
    private AudioSource _audioSourceSound;

    [SerializeField]
    private AudioSource[] _crossFadeMusicSources;

    [SerializeField]
    private float _crossFadeDuration;

    [SerializeField]
    private SerializedDictionary<string, AudioClip> _audioClipsById;

    [SerializeField]
    private AudioClip[] _musicAudioClips;

    private int _currentMusicIndex;

    private Sequence _crossFadeSequence;

    public IReadOnlyDictionary<string, AudioClip> AudioClipsById => _audioClipsById;

    public void PlaySoundAudioClip(AudioClip clip)
    {
        _audioSourceSound.PlayOneShot(clip);
    }

    public void PlaySoundAudioClipById(string id)
    {
        if (_audioClipsById.TryGetValue(id, out var clip))
        {
            PlaySoundAudioClip(clip);
        }
    }

    public void PlayMusicIfNotPlaying()
    {
        var current = CurrentMusicSource();

        if (!current.isPlaying)
        {
            CrossFadeToNextMusic();
        }
    }

    [ContextMenu(nameof(CrossFadeToPreviousMusic))]
    public void CrossFadeToPreviousMusic()
    {
        CrossFadeInDirection(-1);
    }

    [ContextMenu(nameof(CrossFadeToNextMusic))]
    public void CrossFadeToNextMusic()
    {
        CrossFadeInDirection(1);
    }

    private void CrossFadeInDirection(int direction)
    {
        var current = CurrentMusicSource();
        var next = NextMusicSource();

        var count = _musicAudioClips.Length;

        var nextIndex = _currentMusicIndex + direction;

        if (nextIndex >= count)
        {
            _currentMusicIndex = 0;
        }
        else if (nextIndex < 0)
        {
            _currentMusicIndex = count - 1;
        }
        else
        {
            _currentMusicIndex = nextIndex;
        }

        next.clip = _musicAudioClips[_currentMusicIndex];
        next.Play();

        if (_crossFadeSequence.isAlive)
        {
            _crossFadeSequence.Complete();
        }

        _crossFadeSequence = Sequence.Create();

        var tween1 = AudioSourceVolumeTween(current, 1f, 0f, _crossFadeDuration);
        var tween2 = AudioSourceVolumeTween(next, 0f, 1f, _crossFadeDuration);

        _crossFadeSequence.Group(tween1).Group(tween2).OnComplete(OnCrossFadeComplete);
    }

    private Tween AudioSourceVolumeTween(
        AudioSource audioSource,
        float startValue,
        float endValue,
        float duration
    )
    {
        return Tween.AudioVolume(audioSource, startValue, endValue, duration);
    }

    private void OnCrossFadeComplete()
    {
        var current = CurrentMusicSource();
        current.Stop();

        SwapMusicSources();
    }

    private AudioSource CurrentMusicSource()
    {
        return _crossFadeMusicSources[0];
    }

    private AudioSource NextMusicSource()
    {
        return _crossFadeMusicSources[1];
    }

    private void SwapMusicSources()
    {
        var current = CurrentMusicSource();
        var next = NextMusicSource();

        _crossFadeMusicSources[0] = next;
        _crossFadeMusicSources[1] = current;
    }
}
