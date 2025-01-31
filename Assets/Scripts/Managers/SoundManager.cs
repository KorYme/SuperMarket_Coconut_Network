using UnityEngine;
using AYellowpaper.SerializedCollections;
using System.Collections.Generic;
using System;

public class SoundManager : BasicManager
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] private SerializedDictionary<SoundType, AudioClip> audioClips;
    public IReadOnlyDictionary<SoundType, AudioClip> AudioClips => audioClips;

    private List<Sound> sounds = new List<Sound>();

    class Sound
    {
        public AudioSource Source;
        public SoundType SoundId;
    }

    //declare an enum SoundType : uint16 
    public enum SoundType : Byte
    {
        LobbyMusic = 0x00,
        GameMusic = 0x01,
        ConnectSound = 0x02,
        DisconnectSound = 0x03,
        CoinSound = 0x04,
        AllPlayersReadySound = 0x05,
        PlayerCanceledLaunchSound = 0x06,
        PlayerReadySound = 0x07,
        PlayerUnreadySound = 0x08,
    };

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        base.Awake();

        foreach (var kvp in audioClips)
        {
            Sound sound = new Sound
            {
                Source = gameObject.AddComponent<AudioSource>(),
                SoundId = kvp.Key
            };
            sound.Source.clip = kvp.Value;
            sounds.Add(sound);
        }

        sounds[0].Source.Play();
    }

    public void PlaySound(PlaySoundPacketData data)
    {
        if (data.ShouldStopOtherSounds)
            StopAllSounds();

        Sound sound = sounds.Find(s => s.SoundId == data.SoundType);
        if (sound != null)
        {
            sound.Source.Play();
            sound.Source.loop = data.ShouldLoop;
        }
    }

    private void StopAllSounds()
    {
        foreach (Sound s in sounds)
        {
            s.Source.Stop();
        }
    }
}