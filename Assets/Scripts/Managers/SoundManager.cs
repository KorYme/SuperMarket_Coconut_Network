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

    protected override void Awake()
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

        PlaySound(SoundType.LobbyMusic, true, true);
    }
    
    public void PlaySound(SoundType soundType, bool shouldStopOtherSounds = false, bool shouldLoop = false)
    {
        Sound sound = sounds.Find(s => s.SoundId == soundType);
        if (shouldStopOtherSounds && !sound.Source.isPlaying)
            StopAllSounds();

        if (sound != null && !sound.Source.isPlaying)
        {
            sound.Source.Play();
            sound.Source.loop = shouldLoop;
        }
    }
    
    private void StopAllSounds()
    {
        foreach (Sound s in sounds)
        {
            s.Source.Stop();
        }
    }
    
    public void OnServerStateChanged(ServerStateChangePacketData data)
    {
        if (data.PreviousServerState == ServerStateType.GameEnded)
            PlaySound(SoundType.LobbyMusic, true, true);
        switch (data.CurrentServerState)
        {
            case ServerStateType.WaitingForPlayersConnection:
                break;
            case ServerStateType.WaitingForPlayersReady:
                if (data.PreviousServerState == ServerStateType.LaunchingGame)
                    PlaySound(SoundType.PlayerCanceledLaunchSound);
                break;
            case ServerStateType.LaunchingGame:
                PlaySound(SoundType.AllPlayersReadySound);
                break;
            case ServerStateType.GameRunning:
                PlaySound(SoundType.GameMusic, true, true);
                break;
            case ServerStateType.GameEnded:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public void OnPlayerConnected(PlayerConnectionPacketData _)
    {
        PlaySound(SoundType.ConnectSound);
    }
    
    public void OnPlayerDisconnected(PlayerDisconnectionPacketData _)
    {
        PlaySound(SoundType.DisconnectSound);
    }

    public void OnItemDeposit(ItemDepositPacketData data)
    {
        if (data.IsItemCorrect)
        {
            PlaySound(SoundType.CoinSound);
        }
    }
}