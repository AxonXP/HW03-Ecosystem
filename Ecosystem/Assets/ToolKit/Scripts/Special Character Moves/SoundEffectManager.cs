using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[RequireComponent(typeof(AudioSource))] // Ensures an AudioSource is available
public class SoundEffectManager : MonoBehaviour
{
    [System.Serializable]
    public class SoundClipEntry
    {
        public string name;
        public AudioClip audioClip;
        [Range(0f, 5f)] public float defaultVolume = 1.0f;
        [Range(0.1f, 3f)] public float defaultPitch = 1.0f;
        public bool loopByDefault = false; // If true, PlaySound/StartPlaySound will loop this clip
    }

    [Tooltip("Drag your AudioClip assets here and assign them unique names.")]
    public List<SoundClipEntry> soundClips = new List<SoundClipEntry>();

    private AudioSource _audioSource;
    private Dictionary<string, SoundClipEntry> _soundClipMap;

    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
        {
            // This should ideally not happen due to [RequireComponent]
            // but as a fallback:
            Debug.LogWarning("SoundEffectManager creating AudioSource as one was not found.");
            _audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Initialize the dictionary for faster lookups
        _soundClipMap = new Dictionary<string, SoundClipEntry>();
        foreach (var entry in soundClips)
        {
            if (entry.audioClip == null)
            {
                Debug.LogWarning($"SoundEffectManager: Sound entry '{entry.name}' on '{gameObject.name}' has no AudioClip assigned and will be skipped.");
                continue;
            }
            if (string.IsNullOrEmpty(entry.name))
            {
                Debug.LogWarning($"SoundEffectManager: Sound entry with clip '{entry.audioClip.name}' on '{gameObject.name}' has no custom name assigned and will be skipped. Please provide a unique name.");
                continue;
            }
            if (_soundClipMap.ContainsKey(entry.name))
            {
                Debug.LogWarning($"SoundEffectManager: Duplicate sound name '{entry.name}' found on '{gameObject.name}'. Only the first one will be used.");
                continue;
            }
            _soundClipMap[entry.name] = entry;
        }
    }

    private SoundClipEntry GetSoundClipEntry(string soundName)
    {
        if (_soundClipMap.TryGetValue(soundName, out SoundClipEntry entry))
        {
            return entry;
        }
        Debug.LogWarning($"SoundEffectManager on '{gameObject.name}': Sound clip named '{soundName}' not found.");
        return null;
    }

    /// <summary>
    /// Plays a sound clip. This will stop any currently playing sound on the manager's main AudioSource.
    /// Uses the clip's default volume, pitch, and loop settings.
    /// </summary>
    /// <param name="soundName">The name of the sound clip entry.</param>
    public void PlaySound(string soundName)
    {
        SoundClipEntry entry = GetSoundClipEntry(soundName);
        if (entry != null && entry.audioClip != null)
        {
            _audioSource.Stop(); // Stop current sound before playing new one
            _audioSource.clip = entry.audioClip;
            _audioSource.volume = entry.defaultVolume;
            _audioSource.pitch = entry.defaultPitch;
            _audioSource.loop = entry.loopByDefault;
            _audioSource.Play();
        }
    }

    /// <summary>
    /// Plays a sound clip only if the manager's main AudioSource is not currently playing.
    /// Uses the clip's default volume, pitch, and loop settings.
    /// </summary>
    /// <param name="soundName">The name of the sound clip entry.</param>
    public void StartPlaySound(string soundName)
    {
        if (!_audioSource.isPlaying)
        {
            PlaySound(soundName);
        }
        // Optional: Log if already playing
        // else
        // {
        //    Debug.Log($"SoundEffectManager on '{gameObject.name}': AudioSource is already playing. Did not start '{soundName}'.");
        // }
    }

    public void PlayRandShot(string soundName)
    {
        PlaySoundOneShot(soundName,1,Random.Range(0.25f,1.25f));
    }

    /// <summary>
    /// Plays a sound clip as a one-shot, allowing it to overlap with other sounds.
    /// </summary>
    /// <param name="soundName">The name of the sound clip entry.</param>
    /// <param name="volumeScale">Optional scale factor for the clip's default volume (e.g., 0.5 for half volume).</param>
    /// <param name="pitch">Optional pitch override. If null, uses the clip's default pitch.</param>
    public void PlaySoundOneShot(string soundName, float volumeScale = 1.0f, float? pitch = null)
    {
        SoundClipEntry entry = GetSoundClipEntry(soundName);
        if (entry != null && entry.audioClip != null)
        {
            float finalPitch = pitch.HasValue ? pitch.Value : entry.defaultPitch;
            // Unity's PlayOneShot takes the final volume, not just a scale of AudioSource.volume
            _audioSource.pitch = finalPitch; // Set pitch for this one-shot
            _audioSource.PlayOneShot(entry.audioClip, entry.defaultVolume * volumeScale);
            _audioSource.pitch = entry.defaultPitch; // Reset pitch if it was changed for the main audio source
        }
    }

    /// <summary>
    /// Stops the sound currently playing on the manager's main AudioSource if its clip matches the specified sound name.
    /// This will not stop sounds played with PlaySoundOneShot.
    /// </summary>
    /// <param name="soundName">The name of the sound clip entry that should be stopped.</param>
    public void StopSound(string soundName)
    {
        SoundClipEntry entry = GetSoundClipEntry(soundName);
        if (entry != null && _audioSource.isPlaying && _audioSource.clip == entry.audioClip)
        {
            _audioSource.Stop();
        }
    }

    /// <summary>
    /// Stops any sound currently playing on the manager's main AudioSource.
    /// This will not stop sounds played with PlaySoundOneShot that are still finishing.
    /// </summary>
    public void StopAllSounds()
    {
        _audioSource.Stop();
    }

    /// <summary>
    /// Checks if the main AudioSource is currently playing a specific named sound (not a one-shot).
    /// </summary>
    /// <param name="soundName">The name of the sound clip.</param>
    /// <returns>True if the named sound is playing on the main AudioSource, false otherwise.</returns>
    public bool IsPlaying(string soundName)
    {
        SoundClipEntry entry = GetSoundClipEntry(soundName);
        if (entry != null && entry.audioClip != null)
        {
            return _audioSource.isPlaying && _audioSource.clip == entry.audioClip;
        }
        return false;
    }

    /// <summary>
    /// Sets the volume for the main AudioSource. This will affect subsequent sounds played via PlaySound
    /// and the base volume for PlaySoundOneShot (though PlaySoundOneShot uses the clip's defaultVolume).
    /// To change a clip's default volume, modify it in the list or use the volumeScale in PlaySoundOneShot.
    /// </summary>
    /// <param name="volume">Volume level (0.0 to 1.0).</param>
    public void SetMasterVolume(float volume)
    {
        _audioSource.volume = Mathf.Clamp01(volume);
    }

    /// <summary>
    /// Gets the main AudioSource component used by this manager.
    /// Useful if you need to access more advanced properties of the AudioSource.
    /// </summary>
    /// <returns>The AudioSource component.</returns>
    public AudioSource GetPrimaryAudioSource()
    {
        return _audioSource;
    }
}