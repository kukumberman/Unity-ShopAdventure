using System.Collections.Generic;
using UnityEngine;
using AYellowpaper.SerializedCollections;

public sealed class AudioManager : MonoBehaviour
{
    [SerializeField]
    private AudioSource _audioSourceSound;

    [SerializeField]
    private SerializedDictionary<string, AudioClip> _audioClipsById;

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
}
